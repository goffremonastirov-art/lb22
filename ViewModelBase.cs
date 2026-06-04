using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents.Serialization;
using System.Windows.Input;
using TextEditor.Model;
using TextEditor.Wpf.ViewModel;

namespace TextEditor.Wpf.View
{
    /// <summary>
    /// Логика взаимодействия для TextArea.xaml
    /// </summary>
    public partial class TextArea : UserControl
    {
        public TextArea()
        {
            InitializeComponent();

        }
        private SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
        private CancellationTokenSource cts = new CancellationTokenSource();

        private IComparer<KeyValuePair<ContextClue, string?>> comparer = 
            Comparer<KeyValuePair<ContextClue, string?>>.Create((x, y) => x.Key.Position.Index - y.Key.Position.Index);

        private async void tb_main_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            cts.Cancel();
            cts = new CancellationTokenSource();

            try 
            { 
                await semaphore.WaitAsync();

                await Task.Delay(300);

                CheckContextClues(e.GetPosition(this));
            }
            catch (OperationCanceledException)
            {

            }
            finally
            {
                semaphore.Release();
            }
        }

        private void CheckContextClues(Point position)
        {
            var ctx = (TextAreaViewModel)DataContext;

            if (!ctx.IsReadOnly)
            {
                return;
            }

            int index = tb_main.GetCharacterIndexFromPoint(position, false);

            ctx.CurrentClue = GetClueAt(index, ctx);
            if (ctx.CurrentClue != null)
            {
                Mouse.OverrideCursor = Cursors.Help;
            }
            else Mouse.OverrideCursor = Cursors.Arrow;
        }
        private KeyValuePair<ContextClue, string?>? GetClueAt(int mouseIndex, TextAreaViewModel ctx)
        {
            var currentPosition = new KeyValuePair<ContextClue, string?>(new ContextClue("", "", mouseIndex), "");

            int index = ctx.ContextClues!.BinarySearch(currentPosition, comparer);

            if (index < 0)
            {
                index = ~index - 1;
            }

            if (index >= 0 && index < ctx.ContextClues.Count)
            {
                var candidate = ctx.ContextClues[index].Key;

                if (mouseIndex < candidate.Position.Index + candidate.Position.Length)
                {
                    return ctx.ContextClues[index];
                }
            }

            return null;
        }
    }
}
