//-----------------------------------------------------------------------
// <copyright file="ChatMapper.cs" company="BRAVE NEW MEDIA">
// Copyright (c) BRAVE NEW MEDIA 2022 All Rights Reserved.
// </copyright>
// <author>CHARLOT Judicaël,Michel,Loïs; AVICE Damien</author>
// <date>Fri Oct 21 2022</date>
//-----------------------------------------------------------------------


using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Newtonsoft.Json;
using Unity.Tutorials.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ChatMapper : MonoBehaviour
{
    [SerializeField] private Transform contentParent;
    [SerializeField] private ScrollRect scrollRectChat;
    [SerializeField] private SetChatHeader setChatHeaderPrefab;
    [SerializeField] private ChatOptions chatOptions;
    [SerializeField] private GameObject spacerPrefab;

    [SerializeField] private float verticalScrollbarPositionToScrollPause = 0.02f;
    [SerializeField] private float verticalScrollbarSizeToScrollPause = 0.90f;
    [SerializeField] private float conditionBlockLoopWaitTime = 2f;

    private ListCharacters listCharacters;
    private ListSimplyMedias listSimplyMedias;
    private ListEvents listEvents;
    private Settings settings;

    private Route route;

    private ChatSaved chatSaved;
    private ChatBranch currentBranch;

    private bool canUpdate;
    private bool scrollPause;
    private string condition_block;

    private List<SetChatMessageText> chatMessageTextsToUpdateLocalizedString;
    private AChatMessage lastChatMessage;

    private void Awake()
    {
        var gameManager = GameManager.Instance;

        listCharacters = gameManager.ListCharacters;
        listSimplyMedias = gameManager.ListSimplyMedias;
        listEvents = gameManager.ListEvents;
        settings = gameManager.Settings;
    }

    private void OnEnable()
    {
        scrollRectChat.onValueChanged.AddListener(OnScrollValueChanged);
        settings.OnSelectedLocaleChanged += OnRefreshLocalizedTextForEveryMessage;
    }

    private void OnDisable()
    {
        scrollRectChat.onValueChanged.RemoveListener(OnScrollValueChanged);
        settings.OnSelectedLocaleChanged -= OnRefreshLocalizedTextForEveryMessage;

        ClearChat();
        
        if (!chatSaved.IsNull())
            SaveChat();

        ResetStateChat();
    }

    private void ResetStateChat()
    {
        route = null;
        chatSaved = null;
        currentBranch = null;

        canUpdate = false;
        scrollPause = false;

        chatMessageTextsToUpdateLocalizedString = null;
        lastChatMessage = null;
    }


    private void OnScrollValueChanged(Vector2 scrollValue)
    {
        scrollPause = !(scrollRectChat.verticalNormalizedPosition < verticalScrollbarPositionToScrollPause ||
                        scrollRectChat.verticalScrollbar.size > verticalScrollbarSizeToScrollPause);
    }

    private void OnRefreshLocalizedTextForEveryMessage(Settings.Localization locale)
    {
        foreach (var chatMessage in chatMessageTextsToUpdateLocalizedString)
            chatMessage.UpdateLocalizedText(locale);

        chatOptions.UpdateLocalizedTextOptions(locale);
    }


    public void InitializeChat(Route value)
    {
        route = value;

        currentBranch = JsonConvert.DeserializeObject<ChatBranch>(route.ChatAsset.text,
            new LocalizedTextConverter(),
            new ChatDefinedAttachmentConverter(),
            new ChatDefinedEventConverter(),
            new ChatDefinedVariableConverter());

        ChatBranch.SetParentForEachBranchRecursively(currentBranch);

        chatMessageTextsToUpdateLocalizedString = new List<SetChatMessageText>();

        var chatHeader = Instantiate(setChatHeaderPrefab, contentParent);
        chatHeader.Set(route.Character);

        if (route.HasChatSave)
        {
            ImportSavedChat();
            ScrollDown();
        }
        else
        {
            chatSaved = new ChatSaved();
            canUpdate = true;
        }
    }

    private void ClearChat()
    {
        StopAllCoroutines();
        DOTween.KillAll();

        chatOptions.CloseAndClearImmediate();
        foreach (Transform content in contentParent)
            Destroy(content.gameObject);
    }

    private void SaveChat()
    { 
        route.SaveChat(chatSaved);
        route.SaveVariables();
    }

    private void ImportSavedChat()
    {
        chatSaved = route.LoadChatSaved();
        
        foreach (var itemID in chatSaved.itemsID)
        {
            var item = currentBranch.GetChatItemByID(itemID);
            if (!item.HasAuthor) continue;

            var author = listCharacters.Characters.First(x => x.NameCode == item.author);

            if (item.HasText)
                AddText_Internal(author, item.localizedText, 0f);

            if (item.HasAttachment)
                AddAttachment_Internal(author, item.attachment, 0f);
        }

        ChangeBranchAndIndexWithTargetID(chatSaved.TargetID);
        OnCompleteMessage();
    }

    private void ScrollDown()
    {
        scrollRectChat.DOVerticalNormalizedPos(0f, 0.5f);
    }


    private void Update()
    { 
        if (!canUpdate || scrollPause)
            return;

        canUpdate = false;
        if (currentBranch.CurrentIndex >= currentBranch.items.Length)
        {
            canUpdate = ChatBranch.ChangeToParentBranch(ref currentBranch);
            if (!canUpdate)
                route.IsFinish = true;

            return;
        }

        AddCurrentItemContent();
    }

    private IEnumerator CheckConditionBlock()
    {
        while (gameObject.activeSelf)
        {
            if (GetBooleanFromString(condition_block))
            {
                condition_block = null;
                canUpdate = true;
                break;
            }

            yield return new WaitForSeconds(conditionBlockLoopWaitTime);
        }

        yield return null;
    }

    private void AddCurrentItemContent()
    {
        var item = currentBranch.Item;

        if (item.HasConditionBlock && !GetBooleanFromString(item.condition_block))
        {
            condition_block = item.condition_block;
            StartCoroutine(CheckConditionBlock());
            return;
        }

        if (item.HasConditionSkip && !GetBooleanFromString(item.condition_skip))
        {
            NextItem(currentBranch, false);
            return;
        }

        if (item.HasVariables)
            EvaluateVariables(item.variables);
        
        chatSaved.itemsID.Add(item.ID);

        if (item.HasText)
        {
            AddTextWithTyping(item.author, item.localizedText, () =>
            {
                if (!item.HasAttachment)
                    OnCompleteMessage();
                else
                    DOVirtual.DelayedCall(settings.CurrentReadingSpeed.IntervalTimeBetweenMessages, () =>
                        AddAttachment(item.author, item.attachment, OnCompleteMessage));
            });
        }
        else
        {
            if (item.HasAttachment)
                AddAttachment(item.author, item.attachment, OnCompleteMessage);
            else
                OnCompleteMessage();
        }
        
        if (item.HasEvents)
            ExecuteEvents(item.events);
    }

    
    private bool GetBooleanFromString(string condition)
    {
        return route.Variables.GetBooleanFromString(condition);
    }

    private void EvaluateVariables(IEnumerable<ChatDefinedVariable> chatDefinedVariables)
    {
        foreach (var chatDefinedVariable in chatDefinedVariables)
            route.Variables.EvaluateVariableFromString(chatDefinedVariable.variableName, chatDefinedVariable.expression);
    }

    private void ExecuteEvents(IEnumerable<ChatDefinedEvent> events)
    {
        var eventsToRaise = events.Join(
            listEvents.Events,
            e => e.eventName,
            s => s.name,
            (e, s) => (s, e.parameterString)
        );

        foreach (var (ev, param) in eventsToRaise)
            ev.Raise(param);
    }


    private void AddTextWithTyping(string character, LocalizedText text, Action onComplete = null)
    {
        var characterBot = listCharacters.Characters.First(x => x.NameCode == character);
        var animationAppearDuration = settings.CurrentReadingSpeed.AnimationAppearDuration;

        if (!characterBot.ShouldTyping || animationAppearDuration < 0.001f)
        {
            AddText(characterBot, text, animationAppearDuration, onComplete);
            return;
        }

        var chatTyping = Instantiate(characterBot.ChatMessageTypingPrefab, contentParent);

#if UNITY_EDITOR
        chatTyping.name = $"{character} is writing...";
#endif // UNITY_EDITOR

        chatTyping.Set(characterBot, 0.05f / settings.CurrentReadingSpeed.TypingDelayPerCharacter,
            animationAppearDuration);
        RemovePreviousAvatarIfIdentical(chatTyping);

        StartCoroutine(OnNewMessage());

        var delay = text.GetLocalizedString(settings.CurrentLocalization.Locale).Length *
                    settings.CurrentReadingSpeed.TypingDelayPerCharacter;

        DOVirtual.DelayedCall(delay, () =>
            {
                var siblingIndex = chatTyping.transform.GetSiblingIndex();
                Destroy(chatTyping.gameObject);

                var chatMessageText = AddText(characterBot, text, animationAppearDuration);
                chatMessageText.transform.SetSiblingIndex(siblingIndex);
                onComplete?.Invoke();
            });
    }
    
    private SetChatMessageText AddText(Character characterBot, LocalizedText text, float animationAppearDuration, Action onComplete = null)
    {
        var chatMessageText = AddText_Internal(characterBot, text, animationAppearDuration);

        StartCoroutine(OnNewMessage());

        onComplete?.Invoke();
        return chatMessageText;
    }

    private SetChatMessageText AddText_Internal(Character characterBot, LocalizedText text, float animationAppearDuration)
    {
        var chatMessageText = Instantiate(characterBot.ChatMessageTextPrefab, contentParent);
        chatMessageText.Set(characterBot, text, settings.CurrentLocalization, animationAppearDuration);
        RemovePreviousAvatarIfIdentical(chatMessageText);

        chatMessageTextsToUpdateLocalizedString.Add(chatMessageText);
        return chatMessageText;
    }
    
    private void AddAttachment(string character, ChatDefinedAttachment attachment, Action onComplete = null)
    {
        var characterBot = listCharacters.Characters.First(x => x.NameCode == character);
        AddAttachment_Internal(characterBot, attachment, settings.CurrentReadingSpeed.AnimationAppearDuration);

        StartCoroutine(OnNewMessage());
        onComplete?.Invoke();
    }

    private void AddAttachment_Internal(Character characterBot, ChatDefinedAttachment attachment,
        float animationAppearDuration)
    {
        var chatMessageMedia = Instantiate(characterBot.ChatMessageMediaPrefab, contentParent);

#if UNITY_EDITOR
        chatMessageMedia.name = $"{characterBot.NameCode}: {attachment.name} ({attachment.source})";
#endif // UNITY_EDITOR

        AMedia media = Enum.Parse<ChatDefinedAttachment.ESource>(attachment.source, true) switch
        {
            ChatDefinedAttachment.ESource.BagMedia => route.Medias.First(x => x.name == attachment.name),
            ChatDefinedAttachment.ESource.Navigation => route.Navigations.First(x => x.name == attachment.name),
            ChatDefinedAttachment.ESource.SimplyMedia => listSimplyMedias.SimplyMedias.First(x => x.name == attachment.name),
            _ => null
        };
        chatMessageMedia.Set(characterBot, media, animationAppearDuration);
        RemovePreviousAvatarIfIdentical(chatMessageMedia);
    }


    private void RemovePreviousAvatarIfIdentical<T>(ASetChatMessage<T> setChatMessage)
        where T : AChatMessage
    {
        if (lastChatMessage == null)
        {
            lastChatMessage = setChatMessage.ChatMessage;
            return;
        }

        if (lastChatMessage.Avatar == setChatMessage.Character.Avatar)
        {
            lastChatMessage.ActiveAvatar = false;
        }
        else
        {
            var spacer = Instantiate(spacerPrefab, contentParent);
            spacer.transform.SetOffsetSiblingIndex(-1);
#if UNITY_EDITOR
            spacer.name = "___";
#endif // UNITY_EDITOR
        }

        lastChatMessage = setChatMessage.ChatMessage;
    }

    private IEnumerator OnNewMessage()
    {
        var verticalScrollPos = scrollRectChat.verticalNormalizedPosition;
        var verticalScrollSize = scrollRectChat.verticalScrollbar.size;
        
        yield return null;

        if (verticalScrollPos < verticalScrollbarPositionToScrollPause ||
            verticalScrollSize > verticalScrollbarSizeToScrollPause)
            ScrollDown();
    }


    private void OnCompleteMessage()
    {
        var item = currentBranch.Item;

        if (item.options is { Length: > 0 })
            SetOptions(item);
        else
            NextItem(currentBranch);
    }

    private void SetOptions(ChatItem item)
    {
        chatOptions.Clear();
        for (var i = 0; i < item.options.Length; ++i)
        {
            var tmp = i;
            chatOptions.AddOption(item.options[i].localizedText, settings.CurrentLocalization, () =>
            {
                currentBranch = currentBranch.Item.options[tmp];
                currentBranch.CurrentIndex = 0;
                chatOptions.Close();
                ScrollDown();

                canUpdate = true;
            });
        }

        StartCoroutine(OnOpenOptions());
    }

    private IEnumerator OnOpenOptions()
    {
        yield return null;
        chatOptions.Open();
    }

    private void NextItem(ChatBranch branch, bool useTargetID = true)
    {
        DOVirtual.DelayedCall(settings.CurrentReadingSpeed.IntervalTimeBetweenMessages, () =>
        {
            if (!useTargetID || string.IsNullOrEmpty(branch.Item.targetID))
                ++branch.CurrentIndex;
            else
                ChangeBranchAndIndexWithTargetID(branch.Item.targetID);

            canUpdate = true;
        });
    }

    private void ChangeBranchAndIndexWithTargetID(string targetID)
    {
        ChangeBranchAndIndexWithTargetID_Internal(currentBranch.GetLastParent(), targetID);
    }

    private void ChangeBranchAndIndexWithTargetID_Internal(ChatBranch startBranchToFindTarget, string targetID)
    {
        for (var i = 0; i < startBranchToFindTarget.items.Length; ++i)
        {
            if (startBranchToFindTarget.items[i].ID.Equals(targetID))
            {
                currentBranch = startBranchToFindTarget;
                currentBranch.CurrentIndex = i;
                return;
            }

            if (startBranchToFindTarget.items[i].options is not { Length: > 0 }) continue;
            foreach (var newBranch in startBranchToFindTarget.items[i].options)
                ChangeBranchAndIndexWithTargetID_Internal(newBranch, targetID);
        }
    }
}