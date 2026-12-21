using UnityEngine;

// Segnaposto: il menu completo arriva nel commit successivo.
public class BestieMainMenu : MonoBehaviour
{
    public static BestieMainMenu Instance;
    private void Awake() { Instance = this; }
    private void OnDestroy() { if (Instance == this) Instance = null; }
}
