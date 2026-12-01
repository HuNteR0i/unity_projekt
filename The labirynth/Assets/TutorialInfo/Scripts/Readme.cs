using System;
using UnityEngine;

public class Readme : ScriptableObject
{
    // Icon, title, and content displayed in the project instructions.
    public Texture2D icon;
    public string title;
    public Section[] sections;
    // Indicates whether the instruction layout has been loaded by the editor.
    public bool loadedLayout;

    [Serializable]
    public class Section
    {
        // A single instruction section with a heading, text, and link.
        public string heading, text, linkText, url;
    }
}
