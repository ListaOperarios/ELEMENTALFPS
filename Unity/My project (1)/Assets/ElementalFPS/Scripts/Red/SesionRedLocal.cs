using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace ElementalFPS.Red
{
    [RequireComponent(typeof(NetworkManager), typeof(UnityTransport))]
    public sealed class SesionRedLocal : MonoBehaviour
    {
        private NetworkManager red;
        private string estado = "Inicia Host en el editor principal y Cliente en Player 2.";

        private void Awake()
        {
            red = GetComponent<NetworkManager>();
            GetComponent<UnityTransport>().SetConnectionData("127.0.0.1", 7777, "127.0.0.1");
            red.ConnectionApprovalCallback = Aprobar;
        }

        private void Aprobar(NetworkManager.ConnectionApprovalRequest solicitud,
            NetworkManager.ConnectionApprovalResponse respuesta)
        {
            bool esHost = solicitud.ClientNetworkId == NetworkManager.ServerClientId;
            respuesta.Approved = esHost || red.ConnectedClientsIds.Count < 2;
            respuesta.CreatePlayerObject = respuesta.Approved;
            respuesta.Position = new Vector3(esHost ? -2f : 2f, 0f, esHost ? -3f : 3f);
            respuesta.Rotation = Quaternion.Euler(0f, esHost ? 25f : 205f, 0f);
            if (!respuesta.Approved) respuesta.Reason = "La prueba local admite dos jugadores.";
        }

        private void OnGUI()
        {
            if (!red) return;
            GUILayout.BeginArea(new Rect(12, 12, 360, 132), GUI.skin.box);
            if (red.IsListening)
            {
                GUILayout.Label(red.IsHost ? "Host local" : red.IsConnectedClient ? "Cliente conectado" : "Conectando…");
                GUILayout.Label("WASD · Ratón · Esc libera el cursor");
                if (GUILayout.Button("Desconectar")) red.Shutdown();
            }
            else
            {
                GUILayout.Label(estado);
                if (GUILayout.Button("Iniciar Host") && !red.StartHost())
                    estado = "El host no pudo arrancar. Revisa la consola y el puerto 7777.";
                if (GUILayout.Button("Conectar Cliente") && !red.StartClient())
                    estado = "El cliente no pudo arrancar. Revisa la consola.";
            }
            GUILayout.EndArea();
        }
    }
}
