//-----------------------------------------------------------------------
// <copyright file="ChatItem.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Feb 20 2023</date>
//-----------------------------------------------------------------------


public class ChatItem
{
    public string ID;
    public string author;
    
    public string condition_skip;
    public string condition_block;
    public LocalizedText localizedText;
    public ChatDefinedAttachment attachment;
    public ChatDefinedOption[] options;
    public ChatDefinedEvent[] events;
    public ChatDefinedVariable[] variables;
    public string targetID;

    public bool HasAuthor => !string.IsNullOrEmpty(author);
    public bool HasID => !string.IsNullOrEmpty(ID);
    public bool HasText => localizedText != null && !localizedText.IsNull();
    public bool HasAttachment => attachment != null && !attachment.IsNull();
    public bool HasOptions => options is { Length: > 0 };
    public bool HasEvents => events is { Length: > 0 };
    public bool HasVariables => variables is { Length: > 0 };
    public bool HasConditionSkip => condition_skip is { Length: > 0 };
    public bool HasConditionBlock => condition_block is { Length: > 0 };
}