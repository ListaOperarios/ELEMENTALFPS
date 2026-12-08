using ElementalFPS.Combate;
using ElementalFPS.Datos;
using ElementalFPS.Red;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ElementalFPS.Editor
{
    internal static class PrepararPruebaCombate
    {
        private const string Prefab = "Assets/ElementalFPS/Prefabs/JugadorRedLocal.prefab";

        [MenuItem("ElementalFPS/Preparar prueba de combate local")]
        private static void Preparar() => Preparar(false);

        [MenuItem("ElementalFPS/Preparar prueba de rondas local")]
        private static void PrepararRondas() => Preparar(true);

        private static void Preparar(bool conRondas)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var catalogo = AssetDatabase.LoadAssetAtPath<Catalogo>(GeneradorDatosGDD.RutaCatalogo);
            if (!catalogo)
            {
                Debug.LogError("Genera los datos desde GDD antes de preparar la prueba.");
                return;
            }

            PrepararPruebaRedLocal.Preparar();
            var escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (escena.name != "PruebaRedLocal") return;

            var raiz = PrefabUtility.LoadPrefabContents(Prefab);
            try
            {
                if (!raiz.GetComponent<SaludRed>())
                    raiz.AddComponent<SaludRed>();
                if (!raiz.GetComponent<ArmaPruebaRed>())
                    raiz.AddComponent<ArmaPruebaRed>();
                if (!raiz.GetComponent<RondaJugadorRed>())
                    raiz.AddComponent<RondaJugadorRed>();
                PrefabUtility.SaveAsPrefabAsset(raiz, Prefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(raiz);
            }

            var sesion = Object.FindAnyObjectByType<SesionRedLocal>();
            if (!sesion)
            {
                Debug.LogError("La escena no tiene una sesión de red local.");
                return;
            }

            var prueba = sesion.GetComponent<PruebaCombateLocal>();
            if (!prueba) prueba = sesion.gameObject.AddComponent<PruebaCombateLocal>();
            var datos = new SerializedObject(prueba);
            datos.FindProperty("catalogo").objectReferenceValue = catalogo;
            datos.ApplyModifiedPropertiesWithoutUndo();
            var rondas = sesion.GetComponent<PruebaRondasLocal>();
            if (conRondas && !rondas) rondas = sesion.gameObject.AddComponent<PruebaRondasLocal>();
            if (rondas)
            {
                var datosRondas = new SerializedObject(rondas);
                datosRondas.FindProperty("catalogo").objectReferenceValue = catalogo;
                datosRondas.ApplyModifiedPropertiesWithoutUndo();
                rondas.enabled = conRondas;
            }
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
        }
    }
}
