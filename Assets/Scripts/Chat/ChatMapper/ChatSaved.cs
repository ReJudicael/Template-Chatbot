//-----------------------------------------------------------------------
// <copyright file="ChatSaved.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Feb 20 2023</date>
//-----------------------------------------------------------------------


using System.Collections.Generic;
using System.Linq;

public class ChatSaved
{
    public List<string> itemsID = new();

    public string TargetID => itemsID.Last();
    
    public bool IsNull() => itemsID == null || itemsID.Count == 0;
}