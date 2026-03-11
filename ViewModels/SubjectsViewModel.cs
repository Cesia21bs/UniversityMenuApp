using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using UniversityMenuApp.Interface;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class SubjectsViewModel : ObservableObject
{
    private readonly ISubjectsRepository _repository;
    public ObservableCollection<Subjets> Subjects { get; } = new();

    [ObservableProperty] private string subjectName = string.Empty;

    public SubjectsViewModel()
    {
        _repository = new SubjectsRepository();
        LoadData();
    }

    private void LoadData()
    {
        Subjects.Clear();
        foreach (var item in _repository.GetAll()) Subjects.Add(item);
    }

    [RelayCommand]
    private void Save()
    {
        _repository.Add(new Subjets { name = SubjectName });
        SubjectName = string.Empty;
        LoadData();
    }
}