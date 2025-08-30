using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new TaskSchedulerContext())
        {
            // Criar uma nova tarefa (Create)
            var newTask = new Task
            {
                Title = "Finalizar relatório mensal",
                Description = "Revisar todos os dados e formatar o documento.",
                DueDate = DateTime.Now.AddDays(7),
                Status = TaskStatus.Pending,
                Priority = TaskPriority.High
            };
            context.Tasks.Add(newTask);
            context.SaveChanges();
            Console.WriteLine($"Tarefa '{newTask.Title}' adicionada com sucesso!");

            // Ler todas as tarefas (Read)
            Console.WriteLine("\nTarefas na base de dados:");
            var allTasks = context.Tasks.ToList();
            foreach (var task in allTasks)
            {
                Console.WriteLine($"- ID: {task.Id}, Título: {task.Title}, Status: {task.Status}");
            }

            // Atualizar uma tarefa (Update)
            var taskToUpdate = context.Tasks.FirstOrDefault(t => t.Title == "Finalizar relatório mensal");
            if (taskToUpdate != null)
            {
                taskToUpdate.Status = TaskStatus.Completed;
                context.SaveChanges();
                Console.WriteLine($"\nTarefa '{taskToUpdate.Title}' atualizada para o status: {taskToUpdate.Status}");
            }

            // Deletar uma tarefa (Delete)
            var taskToDelete = context.Tasks.FirstOrDefault(t => t.Title == "Finalizar relatório mensal");
            if (taskToDelete != null)
            {
                context.Tasks.Remove(taskToDelete);
                context.SaveChanges();
                Console.WriteLine($"\nTarefa '{taskToDelete.Title}' deletada com sucesso!");
            }
        }
    }
}