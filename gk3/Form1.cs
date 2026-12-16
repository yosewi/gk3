using gk3.Features.Bezier;
using gk3.Features.Brush;
using gk3.Features.Filters;
using gk3.Features.Gradients;
using gk3.Features.Histogram;
using gk3.Features.Imaging;

namespace gk3
{
    public partial class Form1 : Form
    {
        private readonly EditedImage _image = new EditedImage();
        private readonly CircularBrush _brush = new CircularBrush();

        // Krzywa Własnej funkcji. Zostaje zapamiętana przy przełączaniu filtrów.
        private BezierCurve _customCurve = CurvePreset.All[0].CreateCurve();

        // Pozycja kursora nad obrazem (do rysowania obrysu pędzla), null gdy kursor jest poza obrazem.
        private Point? _cursorPosition;

        public Form1()
        {
            InitializeComponent();
            ConnectFilterControls();
            ConnectCurvePresets();
            ConnectBrush();
            UpdateParameterControls();
            UpdateModeControls();
        }

        // Filtry
        private void ConnectFilterControls()
        {
            foreach (RadioButton radio in new[] { rbNone, rbNegation, rbBrightness, rbGamma, rbContrast, rbCustom })
            {
                radio.CheckedChanged += (sender, e) =>
                {
                    if (radio.Checked)
                        UpdateParameterControls();
                };
            }

            nudParam.ValueChanged += (sender, e) => UpdateCurveEditor();
            btnApply.Click += (sender, e) => ApplyToWholeImage();
        }

        // Podpis, zakres i wartość domyślna parametru zależą od wybranego filtra.
        private void UpdateParameterControls()
        {
            if (rbBrightness.Checked)
                SetParameter("Przesunięcie c:", -255, 255, 40, 5);
            else if (rbGamma.Checked)
                SetParameter("Gamma γ:", 0.1m, 5, 0.5m, 0.1m);
            else if (rbContrast.Checked)
                SetParameter("Współczynnik k:", 0, 5, 1.5m, 0.1m);
            else
            {
                lblParam.Text = "Parametr:";
                nudParam.Enabled = false;
            }

            UpdateCurveEditor();
        }

        private void SetParameter(string label, decimal minimum, decimal maximum, decimal value, decimal increment)
        {
            lblParam.Text = label;
            nudParam.Enabled = true;
            nudParam.Minimum = minimum;
            nudParam.Maximum = maximum;
            nudParam.Increment = increment;
            nudParam.Value = value;
        }

        // Tablica przekształcenia dla filtra zaznaczonego w interfejsie.
        private TransformTable CreateSelectedTable()
        {
            double parameter = (double)nudParam.Value;

            if (rbNegation.Checked) return FunctionFilters.Negation();
            if (rbBrightness.Checked) return FunctionFilters.Brightness(parameter);
            if (rbGamma.Checked) return FunctionFilters.Gamma(parameter);
            if (rbContrast.Checked) return FunctionFilters.Contrast(parameter);
            if (rbCustom.Checked) return _customCurve.ToTransformTable();
            return FunctionFilters.Identity();
        }

        private void ApplyToWholeImage()
        {
            if (_image.Original == null || _image.Current == null)
                return;

            CreateSelectedTable().ApplyToImage(_image.Original, _image.Current);
            ShowImage();
        }

        // Krzywa Beziera
        private void ConnectCurvePresets()
        {
            cbPresets.Items.AddRange(CurvePreset.All.ToArray<object>());
            cbPresets.SelectedIndex = 0;

            // Wybór z listy ładuje gotową krzywą i przełącza na Własną funkcję.
            cbPresets.SelectionChangeCommitted += (sender, e) =>
            {
                if (cbPresets.SelectedItem is not CurvePreset preset)
                    return;

                _customCurve = preset.CreateCurve();
                if (rbCustom.Checked)
                    UpdateCurveEditor();
                else
                    rbCustom.Checked = true;
            };
        }

        // Dla Własnej funkcji edytor pozwala zmieniać krzywą, dla pozostałych filtrów tylko pokazuje wykres.
        private void UpdateCurveEditor()
        {
            if (rbCustom.Checked)
                curveEditor.EditCurve(_customCurve);
            else
                curveEditor.ShowFunction(CreateSelectedTable());
        }

        // Tryb: cały obraz / pędzel
        private void ConnectBrush()
        {
            _brush.Radius = tbBrushRadius.Value;
            tbBrushRadius.ValueChanged += (sender, e) =>
            {
                _brush.Radius = tbBrushRadius.Value;
                lblRadius.Text = tbBrushRadius.Value.ToString();
            };

            rbWholeImage.CheckedChanged += (sender, e) => UpdateModeControls();
            rbBrush.CheckedChanged += (sender, e) => UpdateModeControls();

            pbImage.MouseDown += (sender, e) =>
            {
                if (e.Button == MouseButtons.Left && rbBrush.Checked && _image.IsLoaded)
                    _brush.StartStroke(_image, e.Location, CreateSelectedTable());
            };

            pbImage.MouseMove += (sender, e) =>
            {
                _cursorPosition = e.Location;
                _brush.ContinueStroke(_image, e.Location);

                if (rbBrush.Checked)
                    pbImage.Invalidate();
            };

            // Histogram liczymy po zakończeniu pociągnięcia, a nie przy każdym ruchu myszy.
            pbImage.MouseUp += (sender, e) =>
            {
                if (!_brush.IsPainting)
                    return;

                _brush.EndStroke();
                UpdateHistograms();
            };

            pbImage.MouseLeave += (sender, e) =>
            {
                _cursorPosition = null;
                pbImage.Invalidate();
            };

            pbImage.Paint += (sender, e) =>
            {
                if (rbBrush.Checked && _image.IsLoaded && _cursorPosition is Point position)
                    _brush.DrawOutline(e.Graphics, position);
            };
        }

        // Zastosuj działa na cały obraz; w trybie pędzla filtr nakłada się malując myszą.
        private void UpdateModeControls()
        {
            btnApply.Enabled = rbWholeImage.Checked;
            tbBrushRadius.Enabled = rbBrush.Checked;
            pbImage.Cursor = rbBrush.Checked ? Cursors.Cross : Cursors.Default;
            pbImage.Invalidate();
        }

        // Wyświetlanie
        private void ShowImage()
        {
            pbImage.Image = _image.Current;
            pbImage.Invalidate();
            UpdateHistograms();
        }

        private void UpdateHistograms()
        {
            ColorHistogram? histogram = _image.Current == null ? null : ColorHistogram.Compute(_image.Current);
            histR.SetValues(histogram?.Red);
            histG.SetValues(histogram?.Green);
            histB.SetValues(histogram?.Blue);
        }

        // Menu
        private void miOpen_Click(object? sender, EventArgs e)
        {
            if (ofdOpen.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                pbImage.Image = null;
                _image.Load(ofdOpen.FileName, pnlImage.ClientSize);
            }
            catch (Exception ex)
            {
                ShowError("Nie udało się wczytać obrazu", ex);
            }

            ShowImage();
        }

        // Generuje obraz i ustawia go jako edytowany obraz.
        private void miGenerate_Click(object? sender, EventArgs e)
        {
            pbImage.Image = null;
            _image.SetImage(GradientImage.Create(pnlImage.ClientSize));
            ShowImage();
        }

        private void miSave_Click(object? sender, EventArgs e)
        {
            if (!_image.IsLoaded || sfdSave.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _image.Save(sfdSave.FileName);
            }
            catch (Exception ex)
            {
                ShowError("Nie udało się zapisać obrazu", ex);
            }
        }

        private void miExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ResetImage(object? sender, EventArgs e)
        {
            pbImage.Image = null;
            _image.Reset();
            ShowImage();
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}:\n{ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Dokumentacja
        private void miHelp_Click(object? sender, EventArgs e)
        {
            ShowDocumentation();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                ShowDocumentation();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShowDocumentation()
        {
            string text =
                "Obsługa: File → Otwórz wczytuje obraz. Wybierz filtr w panelu „Filtry”. W trybie „Cały obraz” " +
                "przycisk Zastosuj przekształca cały obraz, a w trybie „Pędzel kołowy” filtr nakłada się, " +
                "malując lewym przyciskiem myszy (promień ustawia suwak). Reset przywraca oryginał.\n\n" +
                "Edytor krzywej (Własna funkcja): lewy klik w puste miejsce dodaje punkt, przeciąganie przesuwa punkt, " +
                "prawy klik na punkcie go usuwa. Lista „Gotowe krzywe” wczytuje przykładową krzywą.\n\n" +
                "Skróty: F1 – dokumentacja.\n\n" +
                "Przekształcenie: każdy filtr to tablica 256 wartości f(0)..f(255). Ta sama tablica zmienia kanały " +
                "R, G i B każdego piksela. Wynik liczymy zawsze z oryginału, więc filtr się nie kumuluje.\n\n" +
                "Krzywa Beziera: punkt krzywej to suma punktów kontrolnych z wagami Bernsteina. Punkty są posortowane " +
                "po x, więc krzywa jest wykresem funkcji. Tablicę liczymy z 2048 próbek krzywej i interpolacji liniowej.\n\n" +
                "Pędzel: zmienia piksele w kole x² + y² ≤ r². Ruch myszy maluje wszystkie piksele w odległości ≤ r " +
                "od odcinka z poprzedniej pozycji, pomijając koło pomalowane poprzednim ruchem.\n\n" +
                "Histogram: liczba pikseli o danej wartości R, G i B, liczona po każdej zmianie obrazu.\n\n" +
                "Gradienty: przycisk Wygeneruj obraz tworzy obraz z trzema paskami (czerwony, zielony i niebieski do białego). " +
                "Każdy pasek ma 4 wiersze po 32 poziomy, interpolowane w RGB, HSV, Lab i Oklab. Oba kolory zamieniamy " +
                "na daną przestrzeń, interpolujemy liniowo każdą składową i wracamy do sRGB. W HSV biały nie ma odcienia, " +
                "więc bierze odcień drugiego koloru.\n\n" +
                "Więcej szczegółów w README i w komentarzach w kodzie.";

            MessageBox.Show(this, text, "Dokumentacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
