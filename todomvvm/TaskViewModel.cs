using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace todomvvm
{
    public class TaskViewModel:BaseViewModel
    {
        private string _newTaskTitle;
        private int taskCount=0;

        public int TaskCount
        {
            get => taskCount;
            set
            {
                if (taskCount != value)
                {
                    taskCount = value;
                    OnPropertyChanged(nameof(TaskCount));
                }
            }
        }
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set
            {
                if(SetProperty(ref _newTaskTitle, value))
                    ((Command)AddTaskCommand).ChangeCanExecute();
            }
        }
        public ObservableCollection<TaskToDo> Tasks { get; }
        public ICommand AddTaskCommand { get; }
        public ICommand ToggleCompletedCommand { get; }
        public TaskViewModel()
        {
            Tasks = new ObservableCollection<TaskToDo>();
            AddTaskCommand = new Command(
                execute: OnAddTask,
                canExecute: () => !string.IsNullOrWhiteSpace(NewTaskTitle)

            );
            ToggleCompletedCommand = new Command<TaskToDo>(OnToggleCompleted);
        }

        public void OnAddTask()
        {
            var newTask = new TaskToDo
            {
                TaskTitle = NewTaskTitle,
                isCompleted = false
            };
            Tasks.Add(newTask);
            OnPropertyChanged(nameof(Tasks));
            NewTaskTitle = string.Empty;
            TaskCount++;
            OnPropertyChanged(nameof(taskCount));
        }
        public void OnToggleCompleted(TaskToDo item) 
        {
            if (item != null)
            {
                item.isCompleted = !item.isCompleted;
                OnPropertyChanged(nameof(Tasks));
            }
        }
        
    }
}





