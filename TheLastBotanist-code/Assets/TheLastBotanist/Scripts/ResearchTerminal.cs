using UnityEngine;

namespace TheLastBotanist
{
    /// <summary>Дослідницький термінал або записка: відкриває запис науковців.</summary>
    public class ResearchTerminal : Interactable
    {
        public int NoteIndex { get; private set; }

        public void Init(int noteIndex, Sprite sprite)
        {
            NoteIndex = noteIndex;
            var sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 0;
            var box = gameObject.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.8f, 0.6f);
        }

        public override string Prompt => "E — прочитати: " + Notes.Get(NoteIndex).Title;
        public override void Interact(Player player) => GameManager.Instance.ReadNote(NoteIndex);
    }
}
