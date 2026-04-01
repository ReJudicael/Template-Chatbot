//-----------------------------------------------------------------------
// <copyright file="BagCategoryGroup.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs</author>
// <date>Mon Oct 17 2022</date>
//-----------------------------------------------------------------------


using TMPro;
using UnityEngine;

public class BagCategoryGroup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI categoryNameText;

    [SerializeField] private TextMeshProUGUI categoryCountText;

    [SerializeField] private Transform itemsParent;

    [SerializeField] private SetMediaContentToBagCellItem setMediaContentToBagCellItemPrefab;

    public string CategoryName
    {
        get => categoryNameText.text;
        set => categoryNameText.text = value;
    }

    public string CategoryCount
    {
        get => categoryCountText.text;
        set => categoryCountText.text = value;
    }

    public Transform ItemsParent => itemsParent;
    public SetMediaContentToBagCellItem SetMediaContentToBagCellItemPrefab => setMediaContentToBagCellItemPrefab;
}