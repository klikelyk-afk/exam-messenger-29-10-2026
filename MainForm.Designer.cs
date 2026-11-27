namespace exam_messenger_29_10_2026
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnToggleServer = new Button();
            lblCurrentUser = new Label();
            label1 = new Label();
            txtRequestUser = new TextBox();
            btnSendRequest = new Button();
            label2 = new Label();
            btnAcceptRequest = new Button();
            btnDeclineRequest = new Button();
            lstRequests = new ListBox();
            lstContacts = new ListBox();
            label3 = new Label();
            label4 = new Label();
            txtRenameContact = new TextBox();
            label5 = new Label();
            btnRenameContact = new Button();
            btnDeleteContact = new Button();
            txtGroupTitle = new TextBox();
            label6 = new Label();
            btnCreateGroup = new Button();
            lstGroups = new ListBox();
            rtbChatHistory = new RichTextBox();
            picPreview = new PictureBox();
            label7 = new Label();
            label8 = new Label();
            txtMessage = new TextBox();
            label9 = new Label();
            btnSendFile = new Button();
            btnSaveAttachment = new Button();
            btnSendImage = new Button();
            btnSendText = new Button();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // btnToggleServer
            // 
            btnToggleServer.Location = new Point(6, 12);
            btnToggleServer.Name = "btnToggleServer";
            btnToggleServer.Size = new Size(142, 33);
            btnToggleServer.TabIndex = 0;
            btnToggleServer.Text = "Start the server";
            btnToggleServer.UseVisualStyleBackColor = true;
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.AutoSize = true;
            lblCurrentUser.Location = new Point(165, 30);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(75, 15);
            lblCurrentUser.TabIndex = 1;
            lblCurrentUser.Text = "current login";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(165, 9);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 2;
            label1.Text = "current login: ";
            // 
            // txtRequestUser
            // 
            txtRequestUser.Location = new Point(12, 73);
            txtRequestUser.Name = "txtRequestUser";
            txtRequestUser.Size = new Size(142, 23);
            txtRequestUser.TabIndex = 3;
            // 
            // btnSendRequest
            // 
            btnSendRequest.Location = new Point(12, 102);
            btnSendRequest.Name = "btnSendRequest";
            btnSendRequest.Size = new Size(142, 28);
            btnSendRequest.TabIndex = 4;
            btnSendRequest.Text = "send chat request";
            btnSendRequest.UseVisualStyleBackColor = true;
            btnSendRequest.Click += btnSendRequest_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 55);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 5;
            label2.Text = "Enter user: ";
            // 
            // btnAcceptRequest
            // 
            btnAcceptRequest.Location = new Point(12, 221);
            btnAcceptRequest.Name = "btnAcceptRequest";
            btnAcceptRequest.Size = new Size(66, 38);
            btnAcceptRequest.TabIndex = 6;
            btnAcceptRequest.Text = "Accept Request";
            btnAcceptRequest.UseVisualStyleBackColor = true;
            btnAcceptRequest.Click += btnAcceptRequest_Click;
            // 
            // btnDeclineRequest
            // 
            btnDeclineRequest.Location = new Point(79, 221);
            btnDeclineRequest.Name = "btnDeclineRequest";
            btnDeclineRequest.Size = new Size(75, 38);
            btnDeclineRequest.TabIndex = 7;
            btnDeclineRequest.Text = "Reject";
            btnDeclineRequest.UseVisualStyleBackColor = true;
            btnDeclineRequest.Click += btnDeclineRequest_Click;
            // 
            // lstRequests
            // 
            lstRequests.FormattingEnabled = true;
            lstRequests.Location = new Point(12, 151);
            lstRequests.Name = "lstRequests";
            lstRequests.Size = new Size(142, 64);
            lstRequests.TabIndex = 8;
            // 
            // lstContacts
            // 
            lstContacts.FormattingEnabled = true;
            lstContacts.Location = new Point(11, 279);
            lstContacts.Name = "lstContacts";
            lstContacts.Size = new Size(142, 64);
            lstContacts.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 133);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 10;
            label3.Text = "Requests: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 261);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 11;
            label4.Text = "Contacts:";
            // 
            // txtRenameContact
            // 
            txtRenameContact.Location = new Point(11, 362);
            txtRenameContact.Name = "txtRenameContact";
            txtRenameContact.Size = new Size(143, 23);
            txtRenameContact.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 346);
            label5.Name = "label5";
            label5.Size = new Size(98, 15);
            label5.TabIndex = 13;
            label5.Text = "Rename Contact:";
            // 
            // btnRenameContact
            // 
            btnRenameContact.Location = new Point(6, 391);
            btnRenameContact.Name = "btnRenameContact";
            btnRenameContact.Size = new Size(72, 23);
            btnRenameContact.TabIndex = 14;
            btnRenameContact.Text = "Rename";
            btnRenameContact.UseVisualStyleBackColor = true;
            btnRenameContact.Click += btnRenameContact_Click;
            // 
            // btnDeleteContact
            // 
            btnDeleteContact.Location = new Point(78, 391);
            btnDeleteContact.Name = "btnDeleteContact";
            btnDeleteContact.Size = new Size(75, 23);
            btnDeleteContact.TabIndex = 15;
            btnDeleteContact.Text = "Delete";
            btnDeleteContact.UseVisualStyleBackColor = true;
            btnDeleteContact.Click += btnDeleteContact_Click;
            // 
            // txtGroupTitle
            // 
            txtGroupTitle.Location = new Point(6, 436);
            txtGroupTitle.Name = "txtGroupTitle";
            txtGroupTitle.Size = new Size(81, 23);
            txtGroupTitle.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 418);
            label6.Name = "label6";
            label6.Size = new Size(46, 15);
            label6.TabIndex = 17;
            label6.Text = "Group: ";
            // 
            // btnCreateGroup
            // 
            btnCreateGroup.Location = new Point(93, 435);
            btnCreateGroup.Name = "btnCreateGroup";
            btnCreateGroup.Size = new Size(60, 23);
            btnCreateGroup.TabIndex = 18;
            btnCreateGroup.Text = "Create";
            btnCreateGroup.UseVisualStyleBackColor = true;
            btnCreateGroup.Click += btnCreateGroup_Click;
            // 
            // lstGroups
            // 
            lstGroups.FormattingEnabled = true;
            lstGroups.Location = new Point(6, 464);
            lstGroups.Name = "lstGroups";
            lstGroups.Size = new Size(147, 64);
            lstGroups.TabIndex = 19;
            // 
            // rtbChatHistory
            // 
            rtbChatHistory.Location = new Point(165, 73);
            rtbChatHistory.Name = "rtbChatHistory";
            rtbChatHistory.Size = new Size(661, 160);
            rtbChatHistory.TabIndex = 20;
            rtbChatHistory.Text = "";
            // 
            // picPreview
            // 
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(165, 258);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(661, 156);
            picPreview.TabIndex = 21;
            picPreview.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(165, 55);
            label7.Name = "label7";
            label7.Size = new Size(98, 15);
            label7.TabIndex = 22;
            label7.Text = "Message history: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(165, 236);
            label8.Name = "label8";
            label8.Size = new Size(210, 15);
            label8.TabIndex = 23;
            label8.Text = "Shows the selected or received image: ";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(159, 436);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(661, 23);
            txtMessage.TabIndex = 24;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(165, 418);
            label9.Name = "label9";
            label9.Size = new Size(140, 15);
            label9.TabIndex = 25;
            label9.Text = "Text message input field: ";
            // 
            // btnSendFile
            // 
            btnSendFile.Location = new Point(492, 464);
            btnSendFile.Name = "btnSendFile";
            btnSendFile.Size = new Size(160, 42);
            btnSendFile.TabIndex = 28;
            btnSendFile.Text = "send file";
            btnSendFile.UseVisualStyleBackColor = true;
            btnSendFile.Click += btnSendFile_Click;
            // 
            // btnSaveAttachment
            // 
            btnSaveAttachment.Location = new Point(658, 465);
            btnSaveAttachment.Name = "btnSaveAttachment";
            btnSaveAttachment.Size = new Size(158, 42);
            btnSaveAttachment.TabIndex = 29;
            btnSaveAttachment.Text = "save the last received file";
            btnSaveAttachment.UseVisualStyleBackColor = true;
            btnSaveAttachment.Click += btnSaveAttachment_Click;
            // 
            // btnSendImage
            // 
            btnSendImage.Location = new Point(326, 464);
            btnSendImage.Name = "btnSendImage";
            btnSendImage.Size = new Size(160, 42);
            btnSendImage.TabIndex = 30;
            btnSendImage.Text = "send a picture";
            btnSendImage.UseVisualStyleBackColor = true;
            btnSendImage.Click += btnSendImage_Click;
            // 
            // btnSendText
            // 
            btnSendText.Location = new Point(160, 464);
            btnSendText.Name = "btnSendText";
            btnSendText.Size = new Size(160, 42);
            btnSendText.TabIndex = 31;
            btnSendText.Text = "Send message";
            btnSendText.UseVisualStyleBackColor = true;
            btnSendText.Click += btnSendText_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(828, 531);
            Controls.Add(btnSendText);
            Controls.Add(btnSendImage);
            Controls.Add(btnSaveAttachment);
            Controls.Add(btnSendFile);
            Controls.Add(label9);
            Controls.Add(txtMessage);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(picPreview);
            Controls.Add(rtbChatHistory);
            Controls.Add(lstGroups);
            Controls.Add(btnCreateGroup);
            Controls.Add(label6);
            Controls.Add(txtGroupTitle);
            Controls.Add(btnDeleteContact);
            Controls.Add(btnRenameContact);
            Controls.Add(label5);
            Controls.Add(txtRenameContact);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lstContacts);
            Controls.Add(lstRequests);
            Controls.Add(btnDeclineRequest);
            Controls.Add(btnAcceptRequest);
            Controls.Add(label2);
            Controls.Add(btnSendRequest);
            Controls.Add(txtRequestUser);
            Controls.Add(label1);
            Controls.Add(lblCurrentUser);
            Controls.Add(btnToggleServer);
            Name = "MainForm";
            Text = "exam-messenger-29-10-2026";
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnToggleServer;
        private Label lblCurrentUser;
        private Label label1;
        private TextBox txtRequestUser;
        private Button btnSendRequest;
        private Label label2;
        private Button btnAcceptRequest;
        private Button btnDeclineRequest;
        private ListBox lstRequests;
        private ListBox lstContacts;
        private Label label3;
        private Label label4;
        private TextBox txtRenameContact;
        private Label label5;
        private Button btnRenameContact;
        private Button btnDeleteContact;
        private TextBox txtGroupTitle;
        private Label label6;
        private Button btnCreateGroup;
        private ListBox lstGroups;
        private RichTextBox rtbChatHistory;
        private PictureBox picPreview;
        private Label label7;
        private Label label8;
        private TextBox txtMessage;
        private Label label9;
        private Button btnSendFile;
        private Button btnSaveAttachment;
        private Button btnSendImage;
        private Button btnSendText;
    }
}