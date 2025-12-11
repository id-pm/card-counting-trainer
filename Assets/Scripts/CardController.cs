using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    internal class CardController : MonoBehaviour
    {
        [NonSerialized]
        public int index = 0;
        private Image _spriteRenderer;
        [SerializeField]
        private Sprite[] spritesArray;
        private void Start()
        {
            _spriteRenderer = GetComponent<Image>();
        }
        private void ChangeImage()
        {
            _spriteRenderer.sprite = spritesArray[index];
        }
    }
}
