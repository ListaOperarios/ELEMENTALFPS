using System;
using ElementalFPS.Red;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ElementalFPS.Editor
{
    internal static class PrepararPruebaRedLocal
    {
        private const string Raiz = "Assets/ElementalFPS";
        private const string Escena = Raiz + "/Escenas/PruebaRedLocal.unity";
        private const string Prefab = Raiz + "/Prefabs/JugadorRedLocal.prefab";

        [MenuItem("ElementalFPS/Preparar prueba de red local")]
        public static void Preparar()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Escena))
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    EditorSceneManager.OpenScene(Escena);
                return;
            }
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Carpeta("Escenas");
            Carpeta("Prefabs");

            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            if (!prefab) prefab = CrearPrefab();

            var suelo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            suelo.name = "Suelo";
            suelo.transform.position = new Vector3(0f, -0.5f, 0f);
            suelo.transform.localScale = new Vector3(24f, 1f, 24f);
            var luz = new GameObject("Luz").AddComponent<Light>();
            luz.type = LightType.Directional;
            luz.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var punto = GameObject.CreatePrimitive(PrimitiveType.Cube);
            punto.name = "Referencia central";
            punto.transform.position = new Vector3(0f, 0.5f, 0f);

            var objetoRed = new GameObject("Red local");
            var transporte = objetoRed.AddComponent<UnityTransport>();
            var red = objetoRed.AddComponent<NetworkManager>();
            red.NetworkConfig = new NetworkConfig
            {
                NetworkTransport = transporte,
                PlayerPrefab = prefab,
                ConnectionApproval = true,
                EnableSceneManagement = false
            };
            objetoRed.AddComponent<SesionRedLocal>();

            if (!EditorSceneManager.SaveScene(escena, Escena))
                throw new InvalidOperationException("No se pudo guardar la escena de prueba.");
        }

        private static GameObject CrearPrefab()
        {
            var raiz = new GameObject("JugadorRedLocal");
            try
            {
                raiz.AddComponent<NetworkObject>();
                raiz.AddComponent<NetworkTransform>(); // Autoridad del servidor por defecto.
                var controlador = raiz.AddComponent<CharacterController>();
                controlador.height = 1.8f;
                controlador.radius = 0.35f;
                controlador.center = Vector3.up * 0.9f;
                controlador.enabled = false;

                var cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                cuerpo.name = "Cuerpo visible";
                cuerpo.transform.SetParent(raiz.transform, false);
                cuerpo.transform.localPosition = Vector3.up * 0.9f;
                cuerpo.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
                UnityEngine.Object.DestroyImmediate(cuerpo.GetComponent<Collider>());
                var frente = GameObject.CreatePrimitive(PrimitiveType.Cube);
                frente.name = "Indicador frontal";
                frente.transform.SetParent(raiz.transform, false);
                frente.transform.localPosition = new Vector3(0f, 1.3f, 0.31f);
                frente.transform.localScale = new Vector3(0.24f, 0.14f, 0.22f);
                UnityEngine.Object.DestroyImmediate(frente.GetComponent<Collider>());

                var vista = new GameObject("Cámara local");
                vista.transform.SetParent(raiz.transform, false);
                vista.transform.localPosition = new Vector3(0f, 1.65f, 0.34f);
                var camara = vista.AddComponent<Camera>();
                camara.nearClipPlane = 0.04f;
                vista.AddComponent<AudioListener>();
                vista.SetActive(false);
                var jugador = new SerializedObject(raiz.AddComponent<JugadorRedLocal>());
                jugador.FindProperty("camara").objectReferenceValue = camara;
                jugador.ApplyModifiedPropertiesWithoutUndo();
                if (System.IO.File.Exists(Prefab))
                    throw new InvalidOperationException("La ruta del prefab ya está ocupada.");
                return PrefabUtility.SaveAsPrefabAsset(raiz, Prefab);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(raiz);
            }
        }

        private static void Carpeta(string nombre)
        {
            if (!AssetDatabase.IsValidFolder(Raiz + "/" + nombre))
                AssetDatabase.CreateFolder(Raiz, nombre);
        }
    }
}
