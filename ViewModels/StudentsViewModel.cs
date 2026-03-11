using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Interface;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class StudentsViewModel : ObservableObject
{
    private readonly IStudentsInterface _repository;
    public ObservableCollection<Student> Students { get; } = new();

    [ObservableProperty]
    private string forfullname = string.Empty;
    [ObservableProperty]
    private string email = string.Empty;

    public StudentsViewModel()
    {
        _repository = new StudentsRepository();
        LoadData();
    }

    private void LoadData()
    {
        Students.Clear();
        foreach (var item in _repository.GetAll()) Students.Add(item);
    }

    [RelayCommand]
    private void Save()
    {
        _repository.Add(new Student { fullname = Forfullname, email = Email });
        Forfullname = string.Empty;
        Email = string.Empty;
        LoadData();
    }
    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
       {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            Title = "Save Students Data"
        };
    }
}

