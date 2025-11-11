using Aula01.DTOs;
using Aula01.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aula01.Controllers;

public class TodoController : ControllerBase
{
    private readonly TodoList _todoList;

    public TodoController(TodoList todoList)
    {
        _todoList = todoList;
    }

    [Route("api/todo")]
    [HttpGet]
    public IActionResult GetTodos()
    {
        var todos = _todoList.Todos;
        return Ok(todos);
    }

    [Route("api/todo/{id}")]    
    public IActionResult GetTodoById(int id)
    {
        var todoSelecionado = _todoList.Todos.Find(todo => todo.Id == id);

        if (todoSelecionado == null)
        {
            return NotFound("Todo não encontrado");
        }

        return Ok(todoSelecionado);
    }

    [Route("api/todo")]
    [HttpPost]
    public IActionResult CreateTodo(TodoDto req)
    {
        var newTodo = new Todo
        {
            Id = req.Id,
            Name = req.Name
        };

        _todoList.Todos.Add(newTodo);

        HttpContext.Response.StatusCode = 201;
        return Ok("Todo criado com sucesso");
    }
}
