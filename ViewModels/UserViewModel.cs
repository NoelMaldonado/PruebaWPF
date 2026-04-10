using PruebaWPF.Commands;
using PruebaWPF.Database;
using PruebaWPF.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace PruebaWPF.ViewModels
{
    internal class UserViewModel : ViewModelBase
    {
        //PARAMETROS
        private readonly Db db;
        private ObservableCollection<UserModel> _users;
        private UserModel _selectedUser;
        private UserModel _editableUser;
        
        //CONSTRUCTOR
        public UserViewModel()
        {
            db = new Db();
            _users = db.GetUsers();
            _selectedUser = new UserModel();
            _editableUser = new UserModel();
        }

        //INSTANCIAS MANIPULABLES DE LA CLASE UserModel
        public UserModel EditableUser
        {
            get => _editableUser;
            set
            {
                _editableUser = value;
                OnPropertyChanged(nameof(EditableUser));
            }
        }

        public UserModel SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                OnPropertyChanged(nameof(SelectedUser));

                if (value != null)
                {
                    EditableUser = new UserModel
                    {
                        Id = value.Id,
                        Nombre = value.Nombre,
                        Apellido = value.Apellido,
                        Email = value.Email,
                        Password = value.Password
                    };
                }
                EditCommand.RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<UserModel> Users
        {
            get => _users;
            set
            {
                if(_users != value)
                {
                    _users = value;
                    OnPropertyChanged(nameof(Users));
                }
            }
        }

        //DEFINICION DE COMANDOS
        public ICommand AddCommand
        {
            get
            {
                return new RelayCommand(AddExecute, AddCanExecute);
            }
        }

        public RelayCommand EditCommand
        {
            get
            {
                return new RelayCommand(EditExecute, EditCanExecute);
            }
        }

        public RelayCommand DeleteCommand
        {
            get
            {
                return new RelayCommand(DeleteExecute, DeleteCanExecute);
            }
        }

        //EJECUCION DE FUNCIONES
        private void AddExecute(Object user)
        {
            db.Add(EditableUser);
            Users = db.GetUsers();
        }

        private bool AddCanExecute(Object user)
        {
            return true;
        }

        private void EditExecute(Object user)
        {
            db.Edit(EditableUser);
            Users = db.GetUsers();

        }

        private bool EditCanExecute(Object user)
        {
            return SelectedUser != null;
        }

        private void DeleteExecute(Object user)
        {
            db.Delete(EditableUser);
            Users = db.GetUsers();
        }

        private bool DeleteCanExecute(Object user)
        {
            return SelectedUser != null;
        }
    }
}
