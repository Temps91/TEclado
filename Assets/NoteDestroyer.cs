using UnityEngine;

[RequireComponent(typeof(Collider))]
public class NoteDestroyer : MonoBehaviour
{
    [SerializeField] private SongGameplayManager gameplayManager;

    private void Awake()
    {
        if (gameplayManager == null)
        {
            gameplayManager = FindFirstObjectByType<SongGameplayManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        SongNoteObject note = other.GetComponent<SongNoteObject>();
        if (note == null)
        {
            note = other.GetComponentInParent<SongNoteObject>();
        }

        if (note == null)
            return;

        if (gameplayManager != null)
        {
            gameplayManager.RegisterMiss();
        }

        Destroy(note.gameObject);
    }
}