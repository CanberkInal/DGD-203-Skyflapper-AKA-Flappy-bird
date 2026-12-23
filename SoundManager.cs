using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;

namespace FlappyBird
{
    // Loads and plays all the sounds and the music
    public class SoundManager
    {
        private SoundEffect wingSound;
        private SoundEffect pointSound;
        private SoundEffect hitSound;
        private SoundEffect dieSound;
        private SoundEffect swooshSound;
        private Song backgroundMusic;

        public void LoadContent(ContentManager content)
        {
            wingSound = content.Load<SoundEffect>("Audio/wing");
            pointSound = content.Load<SoundEffect>("Audio/point");
            hitSound = content.Load<SoundEffect>("Audio/hit");
            dieSound = content.Load<SoundEffect>("Audio/die");
            swooshSound = content.Load<SoundEffect>("Audio/swoosh");
            backgroundMusic = content.Load<Song>("Audio/music");
        }

        // Play(volume, pitch, left-right balance)
        public void PlayWing()   { wingSound.Play(0.5f, 0f, 0f); }
        public void PlayPoint()  { pointSound.Play(0.5f, 0f, 0f); }
        public void PlayHit()    { hitSound.Play(0.6f, 0f, 0f); }
        public void PlayDie()    { dieSound.Play(0.6f, 0f, 0f); }
        public void PlaySwoosh() { swooshSound.Play(0.5f, 0f, 0f); }

        public void PlayMusic()
        {
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Volume = 0.35f;
            MediaPlayer.Play(backgroundMusic);
        }
    }
}
