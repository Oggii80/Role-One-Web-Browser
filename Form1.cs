using System.Drawing;
using System.Drawing.Text;

namespace WebBrowser
{
    public partial class roleOneBrowser : Form
    {
        private enum BrowserTheme { Terminal, Netscape } //Sees which theme is active
        private BrowserTheme currentTheme = BrowserTheme.Terminal; //holds the theme state
        private string homepageUrl = "about:blank"; //This will be changeable by the user, it just provides some default string for the user's homepage
        private List<(string Title, string Url)> bookmarks = new List<(string, string)>(); //stores the bookmarks as Title-URL tuples 


        /*For transparency - this next segment was added after completion of components that were needed for
         * grading and was added soleley for my own amusement so it does contain some AI code */
        private List<Keys> konamiCode = new List<Keys>()
        {
            Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left, Keys.Right, Keys.Left, Keys.Right,
            Keys.B, Keys.A
        };
        private List<Keys> currentSequence = new List<Keys>();
        /*Essentially, this will give us an easter egg that allows users to enter in the old Konami Code to change the theme
         * of the browser */
        public roleOneBrowser()
        {
            InitializeComponent();

            /* Part of the Konami Code sequence*/
            this.KeyPreview = true;
            this.KeyDown += RoleOneBrowser_KeyDown;

            InitializeAsync();
        }

        /*Now to make the Konami Code actually detectable! */
        private void RoleOneBrowser_KeyDown(object sender, KeyEventArgs e)
        {
            this.Text = $"Role One Browser - Last Key: {e.KeyCode}";

            //Create the sequence holding only the last 10 key presses
            currentSequence.Add(e.KeyCode);
            if (currentSequence.Count > 10)
            {
                currentSequence.RemoveAt(0); //drops the furthest result
            }
            if (SequenceMatches())
            {
                ToggleTheme();
            }
        }
        private bool SequenceMatches()
        {
            // Need at least 10 keys pressed
            if (currentSequence.Count < konamiCode.Count)
                return false;

            // Compare each key in the sequence
            for (int i = 0; i < konamiCode.Count; i++)
            {
                if (currentSequence[i] != konamiCode[i])
                    return false;
            }

            // All keys match!
            return true;
        }

        // Toggle between Terminal and Netscape themes
        private void ToggleTheme()
        {
            // Play system sound for feedback
            System.Media.SystemSounds.Exclamation.Play();

            // Switch themes based on current theme
            if (currentTheme == BrowserTheme.Terminal)
            {
                // Show transition message
                MessageBox.Show("INITIALIZING GRAPHICAL INTERFACE...",
                               "Welcome to 1995!",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);

                // Apply Netscape theme
                ApplyNetscapeTheme();
            }
            else
            {
                // Show transition message
                MessageBox.Show("RETURNING TO TERMINAL MODE...",
                               "System Command",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);

                // Apply Terminal theme
                ApplyTerminalTheme();
            }

            // Clear the sequence so user can trigger it again
            currentSequence.Clear();
        }




        /*this next section covers an asyncronous initialization of WebView2 which is actually necessary for things like having a 
         * custom homepage and other little goodies we're including in the browser.  This part actually wouldn't be necessary
         * for a simple, bare-bones approach, but since we want to have a bit of fun, we're going to include it. */

        async void InitializeAsync()
        {
            await webView21MainView.EnsureCoreWebView2Async(null);
            ApplyTerminalTheme();//We start off in the old "TRS-80" style
            webView21MainView.CoreWebView2.Navigate(homepageUrl);
            webView21MainView.NavigationCompleted += webView21MainView_NavigationCompleted;

        }

        /*This next part is going to be some pretty...interesting...stuff.  It's not particularly utilitarian, but I had
         * some extra time to work with and I wanted to kinda' play around with the theme of the browser.
         */


        
        private void ApplyTerminalTheme()
        {
            /* This section sets up the old-school color scheme for the form itself*/
            this.BackColor = Color.Black;
            this.ForeColor = Color.Lime;

            /* These set up the color scheme for the address bar itself, along with the old-school text style*/
            txtBoxAddressBar.BackColor = Color.Black;
            txtBoxAddressBar.ForeColor = Color.Lime;
            txtBoxAddressBar.Font = new Font("Another Mans Treasure MIII 64C", 14, FontStyle.Regular); //What can I say, I'm a sucker for nostalgia ><
            txtBoxAddressBar.BorderStyle = BorderStyle.FixedSingle;

            /*Same as before, but with the menu strip */
            menuStrip1.BackColor = Color.Black;
            menuStrip1.ForeColor = Color.Lime;
            menuStrip1.Font = new Font("Another Mans Treasure MIII 64C", 14, FontStyle.Regular);

            /*This takes the Button Style method and applies it to each of the buttons we've created.  I've grouped
             * them all together for clarity*/
            ApplyTerminalButtonStyle(btnGo, "EXEC");
            ApplyTerminalButtonStyle(btnBack, "<<");
            ApplyTerminalButtonStyle(btnForward, ">>");
            ApplyTerminalButtonStyle(btnRefresh, "RELOAD");
            ApplyTerminalButtonStyle(btnHome, "HOME");
            ApplyTerminalButtonStyle(btnAddBookmark, "ADD");
            ApplyTerminalButtonStyle(btnRemoveBookmark, "DEL");

            /* The Bookmarks section is done seperately, and is all grouped together on its own panel*/
            panelBookmarks.BackColor = Color.Black;
            lblBookmarks.BackColor = Color.Black;
            lblBookmarks.ForeColor = Color.Lime;
            lblBookmarks.Font = new Font("Another Mans Treasure MIII 64C", 14, FontStyle.Bold);
            lstBookmarks.BackColor = Color.Black;
            lstBookmarks.ForeColor = Color.Lime;
            lstBookmarks.Font = new Font("Another Mans Treasure MIII 64C", 14, FontStyle.Regular);

            /*In order to play well with the "Konami Code", we set the currentTheme variable to match*/
            currentTheme = BrowserTheme.Terminal;
        }

        /*This is what is implemented in each of those button style commands
         It's fairly straightforward, using the same back and fore colors, font, button borders, etc., and can 
        be applied to any button we want to apply it to*/
        private void ApplyTerminalButtonStyle(Button btn, string text)
        {
            btn.BackColor = Color.Black;
            btn.ForeColor = Color.Lime;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.Lime;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = new Font("Another Mans Treasure MIII 64C", 14, FontStyle.Bold);
            btn.Text = text;
        }

        /*This next section changes the style to match more of a 1990's aesthetic - peak internet culture!
         Remember good ole' Netscape?  This entire segment runs exactly the same as our "Terminal" theme, with changes
        being made to hearken to the old-school browser style*/

        private void ApplyNetscapeTheme()
        {
            this.BackColor = Color.FromArgb(192, 192, 192);
            this.ForeColor = Color.Black;


            txtBoxAddressBar.BackColor = Color.White;
            txtBoxAddressBar.ForeColor = Color.Black;
            txtBoxAddressBar.Font = new Font("Times New Roman", 12, FontStyle.Regular); //What can I say, I'm a sucker for nostalgia ><
            txtBoxAddressBar.BorderStyle = BorderStyle.Fixed3D;

            menuStrip1.BackColor = Color.FromArgb(192, 192, 192);
            menuStrip1.ForeColor = Color.Black;
            menuStrip1.Font = new Font("Times New Roman", 12, FontStyle.Regular);

            ApplyNetscapeButtonStyle(btnGo, "Go!");
            ApplyNetscapeButtonStyle(btnBack, "Back");
            ApplyNetscapeButtonStyle(btnForward, "Forward");
            ApplyNetscapeButtonStyle(btnRefresh, "Reload");
            ApplyNetscapeButtonStyle(btnHome, "Home");
            ApplyNetscapeButtonStyle(btnAddBookmark, "Add");
            ApplyNetscapeButtonStyle(btnRemoveBookmark, "Remove");

            panelBookmarks.BackColor = Color.FromArgb(192, 192, 192);
            lblBookmarks.BackColor = Color.FromArgb(192, 192, 192);
            lblBookmarks.ForeColor = Color.Black;
            lblBookmarks.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            lstBookmarks.BackColor = Color.White;
            lstBookmarks.ForeColor = Color.Black;
            lstBookmarks.Font = new Font("Times New Roman", 12, FontStyle.Regular);
            currentTheme = BrowserTheme.Netscape;
        }

        private void ApplyNetscapeButtonStyle(Button btn, string text)
        {
            btn.BackColor = Color.FromArgb(192, 192, 192);
            btn.ForeColor = Color.Black;
            btn.FlatStyle = FlatStyle.System;
            btn.Font = new Font("Times New Roman", 12, FontStyle.Regular);
            btn.Text = text;
            btn.UseVisualStyleBackColor = true;
        }


        /*the methods we'll need for the navigation buttons are included in the WebView2 package, which simplifies this section quite a bit.
        */
        private void UpdateNavigationButtons()
        {
            btnBack.Enabled = webView21MainView.CanGoBack;
            btnForward.Enabled = webView21MainView.CanGoForward;
        }
        private void webView21MainView_NavigationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            txtBoxAddressBar.Text = webView21MainView.Source.ToString();
            UpdateNavigationButtons();
        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            //When this button is clicked, the value of the string variable is changed to contain it.
            string banana = txtBoxAddressBar.Text.Trim(); //moved the Trim function here for simplification

            if (!banana.StartsWith("http"))
            {
                banana = "http://" + banana;
            }
            if (string.IsNullOrWhiteSpace(banana)) //shortened for brevity
            {
                MessageBox.Show("Caution", "Unable to navigate to a site you don't enter the URL for.", MessageBoxButtons.OK);
                return;
            }
            else
            {
                webView21MainView.CoreWebView2.Navigate(banana); //actually goes to the website
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit(); //Always gotta' have a way out!
        }

        /*Although the 'Go' Button was previously wired up, I've grouped the remaining button controls in this section
         * fortunately, they're fairly intuitive - the back button goes back, the forward button navigates forward, etc.
         * the coding follows a similar pattern to the 'Go' button, fortunately. */

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (webView21MainView.CanGoBack)
            {
                webView21MainView.GoBack(); //pretty straight forward.  If you can go back, this lets you go back
            }
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            if (webView21MainView.CanGoForward)
            {
                webView21MainView.GoForward(); //If you can move forward, this allows you to go forward.
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            webView21MainView.Reload(); //Sometimes you just gotta' refresh the page you're on.  This allows that to happen
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            webView21MainView.CoreWebView2.Navigate(homepageUrl);
        }

        private void txtBoxAddressBar_KeyDown(object sender, KeyEventArgs e)
        {
            /* Not being able to simply press "enter" and instead having to rely on button presses in some of my
             * previous work was driving me nuts, so I kinda' fixed that issue for this.  Now if you press enter after typing out 
             * your URL, it'll navigate, same as clicking on the 'go' button! */

            if (e.KeyCode == Keys.Enter)
            {
                btnGo_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }


        /*Pretty simple toggle to go back and forth between themes */
        private void toggleThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentTheme == BrowserTheme.Terminal)
            {
                ApplyNetscapeTheme();
                currentTheme = BrowserTheme.Netscape;
            }
            else
            {
                ApplyTerminalTheme();
                currentTheme = BrowserTheme.Terminal;
            }
        }

        private void btnAddBookmark_Click(object sender, EventArgs e)
        {
            string currentUrl = webView21MainView.Source?.ToString() ?? ""; //first, get the current URL

            if (string.IsNullOrWhiteSpace(currentUrl) || currentUrl == "about:blank") //We don't want to bookmark the actual void, or the about:blank thing we default to
            {
                MessageBox.Show("Bruh", "Bruh", MessageBoxButtons.OK, MessageBoxIcon.Error); //I was gonna' put something a little more meaningful, but since we're being a bit more playful with this browswer, figured, might as well make my kids chuckle with it
                return; //exits method instead of continuing on
            }

            string bookmarkName = PromptForBookmarkName(currentUrl);

            if (!string.IsNullOrWhiteSpace(bookmarkName))
            {
                bookmarks.Add((bookmarkName, currentUrl)); //adds the actual bookmark
                RefreshBookmarksList(); //gotta' update what the user sees, not just the data in the background
            }
        }

        private void btnRemoveBookmark_Click(object sender, EventArgs e)
        {
            if (lstBookmarks.SelectedItems.Count == -1)
            {
                MessageBox.Show("This only works if you actually have something selected.", "Remove Bookmark", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return; //exits the whole method instead of continuing on
            }

            int selectedIndex = lstBookmarks.SelectedIndex; //get the index number of the current selection

            bookmarks.RemoveAt(selectedIndex);//remove the item at the indexed number
            //and refresh the list
            RefreshBookmarksList();
        }

        private void RefreshBookmarksList()
        {
            //anytime we refresh something, we clear it out, similar to how we did with the Jimusho application
            lstBookmarks.Items.Clear();

            //now we can go about re-adding our bookmarks
            foreach (var bookmark in bookmarks)
            {
                lstBookmarks.Items.Add(bookmark.Title);
            }
        }

        private string PromptForBookmarkName(string defaultName)
        {
            //Create a new form to enter in the bookmark information
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Add Bookmark",
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };
            //Add a label to the new form
            Label textLabel = new Label()
            {
                Left = 20,
                Top = 20,
                Text = "Bookmark Name: ",
                AutoSize = true
            };

            //Give it a text box to enter something in
            TextBox textBox = new TextBox()
            {
                Left = 20,
                Top = 45,
                Width = 340,
                Text = defaultName
            };

            /*While this may seem to require a lot of effort to code - it is essentially all a repetition on a theme
             * essentially just create the button, text box, or whatever UI element we want, and simply establish the size
             * based on the top-left location with the height and width and some text...that's pretty much all there is to it.
             * Looks difficult, but actually incredibly simple! */
            Button confirmation = new Button()
            {
                Text = "OK",
                Left = 200,
                Width = 80,
                Top = 75,
                DialogResult = DialogResult.OK
            };
            Button cancel = new Button()
            {
                Text = "Cancel",
                Left = 290,
                Width = 80,
                Top = 75,
                DialogResult = DialogResult.Cancel
            };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            cancel.Click += (sender, e) => { prompt.Close(); };

            //none of this works of course, unless we actually add it to the form we made
            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : ""; //So used to creating void methods, that I nearly forgot to actually return the value we came here for ><
        }

        private void lstBookmarks_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lstBookmarks.SelectedIndex == -1) //if something is selected
                return;
            var bookmark = bookmarks[lstBookmarks.SelectedIndex]; //get the address of the selected bookmark
            webView21MainView.CoreWebView2.Navigate(bookmark.Url); //and navigate there
        }

        private void lstBookmarks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
