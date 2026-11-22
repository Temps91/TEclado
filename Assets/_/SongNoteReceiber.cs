using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SongNoteReceiber : MonoBehaviour
{
    [SerializeField] private int selectedSong = 0;

    [Header("Velocidad de Canciones")]
    [SerializeField] private float estrellitaSpeed = 0.5f;
    [SerializeField] private float himnoSpeed = 1.0f;
    [SerializeField] private float felizCumpleanosSpeed = 1.0f;

    [Header("Prefabs de Notas")]
    [SerializeField] private SongNoteObject c4Prefab;
    [SerializeField] private SongNoteObject d4Prefab;
    [SerializeField] private SongNoteObject e4Prefab;
    [SerializeField] private SongNoteObject f4Prefab;
    [SerializeField] private SongNoteObject g4Prefab;
    [SerializeField] private SongNoteObject a4Prefab;
    [SerializeField] private SongNoteObject b4Prefab;

    [Header("Spawn Points (Do - Si)")]
    [SerializeField] private Transform c4SpawnPoint;
    [SerializeField] private Transform d4SpawnPoint;
    [SerializeField] private Transform e4SpawnPoint;
    [SerializeField] private Transform f4SpawnPoint;
    [SerializeField] private Transform g4SpawnPoint;
    [SerializeField] private Transform a4SpawnPoint;
    [SerializeField] private Transform b4SpawnPoint;

    [Header("Hit Points (Do - Si)")]
    [SerializeField] private Transform c4HitPoint;
    [SerializeField] private Transform d4HitPoint;
    [SerializeField] private Transform e4HitPoint;
    [SerializeField] private Transform f4HitPoint;
    [SerializeField] private Transform g4HitPoint;
    [SerializeField] private Transform a4HitPoint;
    [SerializeField] private Transform b4HitPoint;

    [Header("Configuracion General")]
    [SerializeField] private float noteTravelTime = 2f;
    [SerializeField] private float startDelay = 2f;
    [SerializeField] private float endSongDelay = 1.5f;
    [SerializeField] private string resultsSceneName = "Results";
    [SerializeField] private SongGameplayManager gameplayManager;

    [SerializeField] private List<SongNote> songNotes = new List<SongNote>();

    private int currentNoteIndex;
    private bool songStarted;
    private bool finishingSong;
    private double songStartDspTime;
    private float endTimer;

    private void Start()
    {
        if (gameplayManager == null)
        {
            gameplayManager = FindFirstObjectByType<SongGameplayManager>();
        }

        selectedSong = SongListManager.SelectedSongIndex;

        if (selectedSong == 0)
        {
            LoadEstrellita();
        }
        else if (selectedSong == 1)
        {
            LoadHimnoAlegria();
        }
        else
        {
            LoadFelizCumpleanos();
        }

        Invoke(nameof(StartSong), 1f);
    }

    private void LoadEstrellita()
    {
        songNotes.Clear();
        float t = 0f;
        float step = estrellitaSpeed;

        string[] notes = {
            "C4", "C4", "G4", "G4", "A4", "A4", "G4",
            "F4", "F4", "E4", "E4", "D4", "D4", "C4",
            "G4", "G4", "F4", "F4", "E4", "E4", "D4",
            "G4", "G4", "F4", "F4", "E4", "E4", "D4",
            "C4", "C4", "G4", "G4", "A4", "A4", "G4",
            "F4", "F4", "E4", "E4", "D4", "D4", "C4"
        };

        for (int i = 0; i < notes.Length; i++)
        {
            songNotes.Add(new SongNote(notes[i], t));

            if (i == 6 || i == 13 || i == 20 || i == 27 || i == 34 || i == 41)
            {
                t += step * 2f;
            }
            else
            {
                t += step;
            }
        }
    }

    private void LoadHimnoAlegria()
    {
        songNotes.Clear();
        float t = 0f;
        float step = himnoSpeed;

        string[] notes = {
            "E4", "E4", "F4", "G4", "G4", "F4", "E4", "D4",
            "C4", "C4", "D4", "E4", "E4", "D4", "D4",
            "E4", "E4", "F4", "G4", "G4", "F4", "E4", "D4",
            "C4", "C4", "D4", "E4", "D4", "C4", "C4"
        };

        for (int i = 0; i < notes.Length; i++)
        {
            songNotes.Add(new SongNote(notes[i], t));

            if (i == 13 || i == 28)
            {
                t += step * 1.5f;
            }
            else if (i == 14 || i == 29)
            {
                t += step * 2f;
            }
            else
            {
                t += step;
            }
        }
    }

    private void LoadFelizCumpleanos()
    {
        songNotes.Clear();
        float t = 0f;
        float step = felizCumpleanosSpeed;

        string[] notes = {
            "G4", "G4", "A4", "G4", "C4", "B4",
            "G4", "G4", "A4", "G4", "D4", "C4",
            "G4", "G4", "G4", "E4", "C4", "B4", "A4",
            "F4", "F4", "E4", "C4", "D4", "C4"
        };

        for (int i = 0; i < notes.Length; i++)
        {
            songNotes.Add(new SongNote(notes[i], t));

            if (i == 0 || i == 6 || i == 12)
            {
                t += step * 0.5f;
            }
            else if (i == 5 || i == 11 || i == 18 || i == 24)
            {
                t += step * 2f;
            }
            else
            {
                t += step;
            }
        }
    }

    private void StartSong()
    {
        if (!HasValidSpawnAndHitPoints()) return;

        currentNoteIndex = 0;
        songStartDspTime = AudioSettings.dspTime + startDelay;
        songStarted = true;
    }

    private void Update()
    {
        if (!songStarted || PauseMenuController.IsPaused || finishingSong) return;

        double currentTime = AudioSettings.dspTime - songStartDspTime - PauseMenuController.TotalPausedDspDuration;

        while (currentNoteIndex < songNotes.Count)
        {
            SongNote nextNote = songNotes[currentNoteIndex];
            double spawnTime = nextNote.time - noteTravelTime;

            if (currentTime < spawnTime) break;

            SpawnNote(nextNote);
            currentNoteIndex++;
        }

        if (currentNoteIndex >= songNotes.Count && songNotes.Count > 0)
        {
            float lastNoteTime = songNotes[songNotes.Count - 1].time;
            if (currentTime >= lastNoteTime + endSongDelay)
            {
                finishingSong = true;

                if (gameplayManager != null)
                {
                    gameplayManager.FinishSong();
                }
                else
                {
                    SceneManager.LoadScene(resultsSceneName);
                }
            }
        }
    }

    private void SpawnNote(SongNote songNote)
    {
        SongNoteObject prefab = GetNotePrefab(songNote.note);
        Transform spawnPoint = GetSpawnPoint(songNote.note);
        Transform hitPoint = GetHitPoint(songNote.note);

        if (prefab == null || spawnPoint == null || hitPoint == null) return;

        SongNoteObject newNote = Instantiate(prefab, spawnPoint.position, prefab.transform.rotation);
        newNote.Initialize(songNote.note, hitPoint.position, songNote.time, songStartDspTime, noteTravelTime);
    }

    private bool HasValidSpawnAndHitPoints()
    {
        return c4SpawnPoint != null && d4SpawnPoint != null && e4SpawnPoint != null &&
               f4SpawnPoint != null && g4SpawnPoint != null && a4SpawnPoint != null && b4SpawnPoint != null &&
               c4HitPoint != null && d4HitPoint != null && e4HitPoint != null &&
               f4HitPoint != null && g4HitPoint != null && a4HitPoint != null && b4HitPoint != null;
    }

    private SongNoteObject GetNotePrefab(string note)
    {
        switch (note)
        {
            case "C4": return c4Prefab;
            case "D4": return d4Prefab;
            case "E4": return e4Prefab;
            case "F4": return f4Prefab;
            case "G4": return g4Prefab;
            case "A4": return a4Prefab;
            case "B4": return b4Prefab;
        }
        return null;
    }

    private Transform GetSpawnPoint(string note)
    {
        switch (note)
        {
            case "C4": return c4SpawnPoint;
            case "D4": return d4SpawnPoint;
            case "E4": return e4SpawnPoint;
            case "F4": return f4SpawnPoint;
            case "G4": return g4SpawnPoint;
            case "A4": return a4SpawnPoint;
            case "B4": return b4SpawnPoint;
        }
        return null;
    }

    private Transform GetHitPoint(string note)
    {
        switch (note)
        {
            case "C4": return c4HitPoint;
            case "D4": return d4HitPoint;
            case "E4": return e4HitPoint;
            case "F4": return f4HitPoint;
            case "G4": return g4HitPoint;
            case "A4": return a4HitPoint;
            case "B4": return b4HitPoint;
        }
        return null;
    }
}