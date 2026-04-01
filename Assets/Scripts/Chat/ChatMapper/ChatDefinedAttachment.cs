//-----------------------------------------------------------------------
// <copyright file="ChatDefinedAttachment.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Feb 20 2023</date>
//-----------------------------------------------------------------------


public class ChatDefinedAttachment
{
    public string source;
    public string name;

    public bool IsNull() => string.IsNullOrEmpty(name);

    public enum ESource
    {
        BagMedia,
        Navigation,
        SimplyMedia
    }
}