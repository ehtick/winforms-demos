using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Syncfusion.WinForms.AIAssistView;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using AISettingsWindow;
using System.Runtime.Versioning;
using Syncfusion.Windows.Forms;

namespace AssistViewDemo
{
#if NETCOREAPP
    [SupportedOSPlatform("windows")]
#endif
    public partial class Form1 : Form
    {
        AIAssistViewModel viewModel = new AIAssistViewModel();
        ConversationHistoryViewModel ConversationHistoryViewModel = new ConversationHistoryViewModel();

        public Form1()
        {
            InitializeComponent();

            viewModel.InitAI();

            if (viewModel.CurrentUser != null && !string.IsNullOrEmpty(sfaiAssistView1.User.Name))
            {
                viewModel.CurrentUser = sfaiAssistView1.User;
            }
            else
            {
                sfaiAssistView1.User = viewModel.CurrentUser;
            }

            sfaiAssistView1.Dock = DockStyle.Fill;
			sfaiAssistView1.IsResponseToolBarVisible = true;
            sfaiAssistView1.EnableUserMessageActionBar = true;
            sfaiAssistView1.UserMessageActionBarMode = UserMessageActionBarMode.HoverOrFocus;

            //sfaiAssistView1.Suggestions = viewModel.Suggestion.ToList();
            sfaiAssistView1.Messages = viewModel.Chats;
            sfaiAssistView1.EnableStreaming = true;

            ConfigureConversationHistory();
            ConfigureEmptyView();
            ConfigureEvent();
        }

        private void ConfigureEvent()
        {
            viewModel.PropertyChanged += ViewModel_PropertyChanged;
            //sfaiAssistView1.SuggestionSelected += OnSuggestionSelected;
            sfaiAssistView1.StopRespondingButtonClicked += SfaiAssistView1_StopResponding;
            sfaiAssistView1.ResponseToolBarItemClicked += SfaiAssistView1_ResponseToolBarItemClicked;

            sfaiAssistView1.PromptRequest += async (s, e) =>
            {
                e.Handled = true;
                // Capture the conversation BEFORE the await — the control may deselect
                // it during the internal list re-sort when AssistItems is modified.
                var conversation = e.Conversation;
                bool alreadyInThread = e.IsEditedPrompt || (e.Messages != null && e.Messages.Contains(e.Message));
                await viewModel.SendUserMessageAsync(e.Message.Text, e.Messages, !alreadyInThread, e.Message.Attachments);
                //sfaiAssistView1.Suggestions = viewModel.Suggestion.ToList();
                // Re-select the conversation after the control finishes its layout pass.
                if (conversation != null)
                {
                    sfaiAssistView1.BeginInvoke(new Action(() =>
                    {
                        sfaiAssistView1.LoadConversation(conversation);
                    }));
                }
            };

            viewModel.Chats.CollectionChanged += (s, e) =>
            {
                if (e.Action == NotifyCollectionChangedAction.Add)
                {
                    UpdateButtonState();
                }
            };

            this.Load += Form1_Load;
        }

        private void ConfigureConversationHistory()
        {
            sfaiAssistView1.ShowNavigationView = true;
            sfaiAssistView1.ConversationHeaderText = "Sync AI Assist";
            sfaiAssistView1.Conversations = ConversationHistoryViewModel.Conversations;
            sfaiAssistView1.NavigationHeaderIcon = Image.FromFile(@"Asset\AI_Assist.png");
        }

        private void ConfigureEmptyView()
        {
            sfaiAssistView1.EnableEmptyView = true;
            sfaiAssistView1.Placeholder = "Ask a question...";

            EmptyViewSettings emptyViewSettings = new EmptyViewSettings
            {
                GreetingTitle = "Hey there, {UserName}",
                GreetingSubTitle = "How can I help you today?",
                GreetingFont = new Font("Georgia", 24f),
                GreetingSubTitleColor = Color.Gray,
                GreetingIcon = Image.FromFile(@"Asset\AI_Assist.png"),
                GreetingIconSize = new Size(32, 32)
            };

            sfaiAssistView1.EmptyViewSettings = emptyViewSettings;
        }

        private void UpdateButtonState()
        {
            var messages = viewModel.Chats.OfType<TextMessage>().ToList();
            var botMessages = messages.Where(m => m.Author.Name == "Bot").ToList();
            var latestBot = botMessages.LastOrDefault();

            foreach (var chat in botMessages)
            {
                bool shouldShow = (chat == latestBot);
                sfaiAssistView1.SetToolBarItemVisibility(chat, "Regenerate", shouldShow);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ShowAISettings();
        }

        private void ShowAISettings()
        {
            var demoViewModel = new DemoBrowserViewModel();
            demoViewModel.EndPoint = AISettings.EndPoint;
            demoViewModel.ModelName = AISettings.ModelName;
            demoViewModel.Key = AISettings.Key;

            var settingsForm = new AISettingsForm(demoViewModel);
            settingsForm.StartPosition = FormStartPosition.CenterParent;
            if (settingsForm.ShowDialog(this) == DialogResult.OK)
            {
                viewModel.UpdateAI(demoViewModel.Key, demoViewModel.ModelName, demoViewModel.EndPoint);
            }
        }

        private async void OnSuggestionSelected(object sender, SuggestionSelectedEventArgs e)
        {
            if (e.Item is string plainString)
            {
                await viewModel.SendUserMessageAsync(plainString, (System.Collections.IList)sfaiAssistView1.Messages);
                sfaiAssistView1.Suggestions = viewModel.Suggestion.ToList();
            }
        }

        private void SfaiAssistView1_StopResponding(object sender, EventArgs e)
        {
            viewModel.CancelAIRequest();
        }

        private async void SfaiAssistView1_ResponseToolBarItemClicked(object sender, ResponseToolBarItemClickedEventArgs e)
        {
            if (e.ToolBarItem.ItemType == ResponseToolBarItemType.Regenerate)
            {
                // Conversation messages live in sfaiAssistView1.Messages, not viewModel.Chats.
                var targetList = sfaiAssistView1.Messages as System.Collections.IList ?? viewModel.Chats;
                var lastUserMessage = targetList.OfType<TextMessage>().LastOrDefault(m => m.Author?.Name != "Bot");
                
                if (lastUserMessage != null)
                {
                    await viewModel.SendUserMessageAsync(lastUserMessage.Text, targetList);
                }
            }
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Suggestion")
            {
                //sfaiAssistView1.Suggestions = viewModel.Suggestion.ToList();
            }
        }
    }
}
