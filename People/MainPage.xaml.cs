using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using People.Models;

namespace People;

public partial class MainPage : ContentPage
{
    private Person _selectedPerson;

    public MainPage()
    {
        InitializeComponent();
        peopleList.SelectionChanged += OnPersonSelectionChanged;
    }

    private void OnGradeSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        gradeLabel.Text = $"Nota: {e.NewValue:0.0}";
    }

    private void OnPersonSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedPerson = e.CurrentSelection.FirstOrDefault() as Person;

        if (_selectedPerson is not null)
        {
            nameEntry.Text = _selectedPerson.Name;
            ageEntry.Text = _selectedPerson.Edad > 0 ? _selectedPerson.Edad.ToString() : string.Empty;
            birthDateEntry.Text = _selectedPerson.Nacimiento == default
                ? string.Empty
                : _selectedPerson.Nacimiento.ToString("dd/MM/yyyy");
            activeCheckBox.IsChecked = _selectedPerson.Activo;
            notificationsSwitch.IsToggled = _selectedPerson.RecibirAvisos;
            courseEntry.Text = _selectedPerson.Curso;
            gradeSlider.Value = _selectedPerson.Nota;
            gradeLabel.Text = $"Nota: {_selectedPerson.Nota:0.0}";
        }
    }

    public async void OnNewButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = "";

        if (!int.TryParse(ageEntry.Text, out int edad) || edad < 0)
        {
            statusMessage.Text = "Introduce una edad válida.";
            return;
        }

        if (!TryGetBirthDate(out DateOnly nacimiento))
            return;

        await App.PersonRepo.AddNewPersonAsync(
            nameEntry.Text ?? string.Empty,
            edad,
            nacimiento,
            activeCheckBox.IsChecked,
            notificationsSwitch.IsToggled,
            courseEntry.Text ?? string.Empty,
            gradeSlider.Value);

        statusMessage.Text = App.PersonRepo.StatusMessage;
        ResetForm();
        await RefreshPeopleListAsync();
    }

    public async void OnGetButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = "";
        await RefreshPeopleListAsync();
    }

    public async void OnUpdateButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = "";

        var selected = peopleList.SelectedItem as Person ?? _selectedPerson;
        if (selected is null)
        {
            statusMessage.Text = "Selecciona una persona de la lista para modificar.";
            return;
        }

        if (!int.TryParse(ageEntry.Text, out int edad) || edad < 0)
        {
            statusMessage.Text = "Introduce una edad válida.";
            return;
        }

        if (!TryGetBirthDate(out DateOnly nacimiento))
            return;

        await App.PersonRepo.UpdatePersonAsync(
            selected.Id,
            nameEntry.Text ?? string.Empty,
            edad,
            nacimiento,
            activeCheckBox.IsChecked,
            notificationsSwitch.IsToggled,
            courseEntry.Text ?? string.Empty,
            gradeSlider.Value);

        statusMessage.Text = App.PersonRepo.StatusMessage;
        ResetForm();
        await RefreshPeopleListAsync();
    }

    public async void OnDeleteButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = "";

        var selected = peopleList.SelectedItem as Person ?? _selectedPerson;
        if (selected is null)
        {
            statusMessage.Text = "Selecciona una persona de la lista para eliminar.";
            return;
        }

        await App.PersonRepo.DeletePersonAsync(selected.Id);
        statusMessage.Text = App.PersonRepo.StatusMessage;

        ResetForm();
        await RefreshPeopleListAsync();
    }

    public async void OnClearButtonClicked(object sender, EventArgs args)
    {
        statusMessage.Text = "";

        await App.PersonRepo.ClearPeopleAsync();
        statusMessage.Text = App.PersonRepo.StatusMessage;

        ResetForm();
        await RefreshPeopleListAsync();
    }

    private bool TryGetBirthDate(out DateOnly nacimiento)
    {
        nacimiento = default;
        string texto = birthDateEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(texto))
        {
            statusMessage.Text = "Introduce una fecha de nacimiento (dd/MM/aaaa).";
            return false;
        }

        string[] formatos = ["dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy"];
        if (!DateOnly.TryParseExact(texto, formatos, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out nacimiento))
        {
            statusMessage.Text = "Formato de fecha no válido. Usa dd/MM/aaaa (ej. 15/05/2004).";
            return false;
        }

        return true;
    }

    private void ResetForm()
    {
        _selectedPerson = null;
        peopleList.SelectedItem = null;
        nameEntry.Text = string.Empty;
        ageEntry.Text = string.Empty;
        birthDateEntry.Text = string.Empty;
        activeCheckBox.IsChecked = false;
        notificationsSwitch.IsToggled = false;
        courseEntry.Text = string.Empty;
        gradeSlider.Value = 5.0;
        gradeLabel.Text = "Nota: 5.0";
    }

    private async Task RefreshPeopleListAsync()
    {
        List<Person> people = await App.PersonRepo.GetAllPeopleAsync();
        peopleList.ItemsSource = people;
    }
}