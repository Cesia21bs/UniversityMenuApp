using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using UniversityMenuApp.Interface;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class TeachersViewModel : ObservableObject
{
    private readonly ITeachersInterface _repository;
    public ObservableCollection<Teacher> Teachers { get; } = new();

    [ObservableProperty] private string teacherName = string.Empty;

    public TeachersViewModel()
    {
        _repository = new TeachersRepository();
        LoadData();
    }

    private void LoadData()
    {
        Teachers.Clear();
        foreach (var item in _repository.GetAll()) Teachers.Add(item);
    }

    [RelayCommand]
    private void Save()
    {
        _repository.Add(new Teacher { fullname = TeacherName });
        TeacherName = string.Empty;
        LoadData();
    }
}