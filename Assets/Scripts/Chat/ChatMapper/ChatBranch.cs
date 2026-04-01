//-----------------------------------------------------------------------
// <copyright file="ChatBranch.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Feb 20 2023</date>
//-----------------------------------------------------------------------


using System;

public class ChatBranch
{
    public ChatItem[] items;

    private int _currentIndex;
    private int _parentIndex;
    private ChatBranch _parent;

    public ChatItem Item => items[CurrentIndex];

    public ChatBranch Parent
    {
        get => _parent;
        set => _parent = value;
    }

    public int ParentIndex
    {
        get => _parentIndex;
        set => _parentIndex = value;
    }

    public int CurrentIndex
    {
        get => _currentIndex;
        set => _currentIndex = value;
    }

    
    public ChatBranch GetLastParent()
    {
        return Parent != null ? Parent.GetLastParent() : this;
    }

    public static bool ChangeToParentBranch(ref ChatBranch currentBranch)
    {
        if (currentBranch.Parent == null)
            return false;

        var nextCurrentIndex = currentBranch.ParentIndex;
        currentBranch = currentBranch.Parent;
        currentBranch.CurrentIndex = nextCurrentIndex + 1;

        return true;
    }

    public static void SetParentForEachBranchRecursively(ChatBranch value, ChatBranch parent = null, int index = 0,
        string ID = "#")
    {
        value.Parent = parent;
        value.ParentIndex = index;

        for (var i = 0; i < value.items.Length; ++i)
        {
            ref var item = ref value.items[i];

            if (!item.HasID)
                item.ID = ID + i;

            if (!item.HasOptions)
                continue;

            for (var j = 0; j < item.options.Length; ++j)
                SetParentForEachBranchRecursively(item.options[j], value, i,  $"{item.ID}-{j}-");
        }
    }

    public ChatItem GetChatItemByID(string itemID)
    {
        return itemID.StartsWith("#")
            ? GetChatItemByGeneratedID(itemID, this)
            : GetChatItemByCustomID(itemID, this);
    }

    private static ChatItem GetChatItemByGeneratedID(string itemID, ChatBranch currentBranch)
    {
        var indices = itemID.TrimStart('#').Split('-');
        var intIndices = Array.ConvertAll(indices, int.Parse);

        if (intIndices.Length == 0)
            throw new ArgumentException("Invalid index string.");

        var index = intIndices[0];

        if (intIndices.Length == 1)
        {
            if (currentBranch.items != null && index >= 0 && index < currentBranch.items.Length)
                return currentBranch.items[index];
            throw new IndexOutOfRangeException("Invalid index for this ChatItem.");
        }

        if (currentBranch.items[index].options[intIndices[1]] is not { } option)
            throw new ArgumentException("The corresponding element is not a defined option.");
        
        var remainingIndices = new int[intIndices.Length - 2];
        Array.Copy(intIndices, 2, remainingIndices, 0, remainingIndices.Length);

        return GetChatItemByGeneratedID(string.Join("-", remainingIndices), option);
    }

    private static ChatItem GetChatItemByCustomID(string itemID, ChatBranch currentBranch)
    {
        foreach (var item in currentBranch.items)
        {
            if (item.ID == itemID)
                return item;

            if (item.options == null) continue;

            foreach (var option in item.options)
            {
                var result = GetChatItemByCustomID(itemID, option);
                if (result != null)
                    return result;
            }
        }

        return null;
    }
}