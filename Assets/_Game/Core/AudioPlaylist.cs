using UnityEngine;

// Liste modifiable dans l'Inspector : clic droit > Create > Balle Chari > Playlist.
[CreateAssetMenu(fileName = "Playlist", menuName = "Balle Chari/Playlist")]
public class AudioPlaylist : ScriptableObject
{
    public AudioClip[] menuMusic;
}
