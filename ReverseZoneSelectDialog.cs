using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DnsToolWinForms
{
    /// <summary>
    /// Выбор обратных зон, которые будут обрабатываться при прогоне «добавить недостающие
    /// PTR записи». Показывается до подтверждения прогона; PTR создаются только в
    /// выбранных зонах, записи остальных получают статус "Зона исключена" в отчёте.
    /// </summary>
    public static class ReverseZoneSelectDialog
    {
        /// <summary>Выбранные зоны или null - пользователь отказался от прогона.</summary>
        public static HashSet<string> Show(IWin32Window owner, IEnumerable<string> reverseZones)
        {
            var zones = (reverseZones ?? Enumerable.Empty<string>())
                .OrderBy(z => z, StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (zones.Count == 0) return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var dlg = new Form
            {
                Text = "Обратные зоны для прогона PTR",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                ClientSize = new Size(460, 360),
                Font = new Font("Segoe UI", 9F),
                Icon = AppIcon.Current
            };

            var lblHint = new Label
            {
                Text = "PTR будут создаваться только в выбранных зонах; записи остальных зон\n" +
                       "попадут в отчёт со статусом \"Зона исключена\".",
                Location = new Point(14, 12),
                Size = new Size(430, 36)
            };

            var clb = new CheckedListBox
            {
                CheckOnClick = true,
                Location = new Point(14, 52),
                Size = new Size(430, 240)
            };
            foreach (var z in zones) clb.Items.Add(z, true);

            var btnAll = new Button { Text = "Отметить все", Location = new Point(14, 306), Size = new Size(110, 30) };
            var btnNone = new Button { Text = "Снять все", Location = new Point(130, 306), Size = new Size(110, 30) };
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new Point(246, 306), Size = new Size(100, 30) };
            var btnOk = new Button
            {
                Text = "Продолжить",
                DialogResult = DialogResult.OK,
                Location = new Point(352, 306),
                Size = new Size(100, 30)
            };

            btnAll.Click += (s, e) => { for (var i = 0; i < clb.Items.Count; i++) clb.SetItemChecked(i, true); };
            btnNone.Click += (s, e) => { for (var i = 0; i < clb.Items.Count; i++) clb.SetItemChecked(i, false); };
            btnOk.Click += (s, e) =>
            {
                if (clb.CheckedIndices.Count == 0)
                {
                    MessageBox.Show(dlg, "Не выбрана ни одна зона - прогону некуда создавать PTR.\n" +
                                         "Отметь хотя бы одну зону или нажми Отмена.",
                        "Пустой выбор", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dlg.Close();
            };

            dlg.Controls.AddRange(new Control[] { lblHint, clb, btnAll, btnNone, btnCancel, btnOk });
            dlg.CancelButton = btnCancel;
            dlg.AcceptButton = btnOk;

            if (dlg.ShowDialog(owner) != DialogResult.OK) return null;

            var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in clb.CheckedItems) selected.Add((string)item);
            return selected;
        }
    }
}
