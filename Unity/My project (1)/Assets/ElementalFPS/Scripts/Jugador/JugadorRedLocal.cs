using Unity.Netcode;
using Unity.Netcode.Components;
using ElementalFPS.Combate;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalFPS.Red
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class JugadorRedLocal : NetworkBehaviour
    {
        [SerializeField] private Camera camara;
        [SerializeField] private float velocidad = 5f;
        [SerializeField] private float sensibilidad = 0.12f;

        private CharacterController controlador;
        private SaludRed salud;
        private RondaJugadorRed ronda;
        private ArmaPruebaRed arma;
        private Vector2 movimiento;
        private float giro, inclinacion, velocidadVertical;
        private float ultimoControl;
        private bool capturando;
        private float siguienteSolicitudAutomatica;

        public override void OnNetworkSpawn()
        {
            controlador = GetComponent<CharacterController>();
            salud = GetComponent<SaludRed>();
            ronda = GetComponent<RondaJugadorRed>();
            arma = GetComponent<ArmaPruebaRed>();
            controlador.enabled = IsServer;
            camara.gameObject.SetActive(IsOwner);
            giro = transform.eulerAngles.y;
            ultimoControl = float.NegativeInfinity;
            if (IsOwner) Capturar(true);
        }

        public override void OnNetworkDespawn()
        {
            if (IsOwner) Capturar(false);
            camara.gameObject.SetActive(false);
            if (controlador) controlador.enabled = false;
        }

        private void Update()
        {
            if (!IsSpawned || !IsOwner) return;

            var teclado = Keyboard.current;
            var raton = Mouse.current;
            bool capturaAnterior = capturando;
            if (!Application.isFocused || teclado?.escapeKey.wasPressedThisFrame == true)
                Capturar(false);
            else if (!capturando && raton?.leftButton.wasPressedThisFrame == true)
                Capturar(true);

            bool activo = capturando && Application.isFocused;
            if (activo && raton != null)
            {
                var delta = raton.delta.ReadValue() * sensibilidad;
                giro = Mathf.Repeat(giro + delta.x, 360f);
                inclinacion = Mathf.Clamp(inclinacion - delta.y, -85f, 85f);
            }

            // La vista responde localmente aunque el cuerpo espere el estado del host.
            camara.transform.rotation = Quaternion.Euler(inclinacion, giro, 0f);

            if (activo && capturaAnterior && arma && (!salud || !salud.Muerto))
            {
                if (teclado?.rKey.wasPressedThisFrame == true) arma.PedirRecargaRpc();
                bool pulsado = raton?.leftButton.wasPressedThisFrame == true;
                bool mantener = arma.Automatica && raton?.leftButton.isPressed == true &&
                    Time.unscaledTime >= siguienteSolicitudAutomatica;
                if (pulsado || mantener)
                {
                    siguienteSolicitudAutomatica = Time.unscaledTime + 1f / 30f;
                    arma.PedirDisparoRpc(giro, inclinacion);
                }
            }

            movimiento = activo && teclado != null ? Vector2.ClampMagnitude(new Vector2(
                Pulsada(teclado.dKey) - Pulsada(teclado.aKey),
                Pulsada(teclado.wKey) - Pulsada(teclado.sKey)), 1f) : Vector2.zero;
        }

        private void OnGUI()
        {
            if (!IsSpawned || !IsOwner || !capturando || !arma) return;
            GUI.Label(new Rect(Screen.width / 2f - 4f, Screen.height / 2f - 9f, 16f, 20f), "+");
        }

        private void FixedUpdate()
        {
            if (!IsSpawned) return;
            if (IsOwner && !IsServer) EnviarControlesRpc(movimiento, giro);
            if (!IsServer) return;

            bool entradaVigente = IsOwner || Time.time - ultimoControl <= 0.25f;
            var entrada = entradaVigente && (!salud || !salud.Muerto) && (!ronda || ronda.PermiteCombate)
                ? movimiento : Vector2.zero;
            transform.rotation = Quaternion.Euler(0f, giro, 0f);
            velocidadVertical = controlador.isGrounded && velocidadVertical < 0f
                ? -2f : velocidadVertical + Physics.gravity.y * Time.fixedDeltaTime;
            var direccion = transform.right * entrada.x + transform.forward * entrada.y;
            controlador.Move((direccion * velocidad + Vector3.up * velocidadVertical) * Time.fixedDeltaTime);
        }

        internal void ColocarParaRonda(Vector3 posicion, float orientacion)
        {
            if (!IsServer) return;
            movimiento = Vector2.zero;
            velocidadVertical = 0f;
            giro = orientacion;
            controlador.enabled = false;
            GetComponent<NetworkTransform>().Teleport(posicion, Quaternion.Euler(0f, orientacion, 0f), transform.localScale);
            controlador.enabled = true;
            MirarAlInicioRpc(orientacion);
        }

        [Rpc(SendTo.Owner)]
        private void MirarAlInicioRpc(float orientacion)
        {
            giro = orientacion;
            inclinacion = 0f;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner, Delivery = RpcDelivery.Unreliable)]
        private void EnviarControlesRpc(Vector2 entrada, float orientacion)
        {
            if (!Finito(entrada.x) || !Finito(entrada.y) || !Finito(orientacion)) return;
            movimiento = Vector2.ClampMagnitude(new Vector2(
                Mathf.Clamp(entrada.x, -1f, 1f), Mathf.Clamp(entrada.y, -1f, 1f)), 1f);
            giro = Mathf.Repeat(orientacion, 360f);
            ultimoControl = Time.time;
        }

        private void Capturar(bool valor)
        {
            capturando = valor;
            Cursor.lockState = valor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !valor;
        }

        private static int Pulsada(UnityEngine.InputSystem.Controls.KeyControl tecla) => tecla.isPressed ? 1 : 0;
        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
