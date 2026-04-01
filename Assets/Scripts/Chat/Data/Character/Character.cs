//-----------------------------------------------------------------------
// <copyright file="ACharacter.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "TAVU/Character/Character", order = 1)]
public class Character : ScriptableObject
{
    [SerializeField] private string nameCode;

    [SerializeField] private string displayName;

    [SerializeField] private Sprite avatar;

    [SerializeField] private SetChatMessageMedia chatMessageMediaPrefab;

    [SerializeField] private SetChatMessageText chatMessageTextPrefab;

    [SerializeField] private SetChatMessageTyping chatMessageTypingPrefab;

    
    public string NameCode => nameCode;
    public string DisplayName => displayName;
    public Sprite Avatar => avatar;
    public SetChatMessageMedia ChatMessageMediaPrefab => chatMessageMediaPrefab;
    public SetChatMessageText ChatMessageTextPrefab => chatMessageTextPrefab;
    public SetChatMessageTyping ChatMessageTypingPrefab => chatMessageTypingPrefab;

    public bool ShouldTyping => ChatMessageTypingPrefab != null;
}