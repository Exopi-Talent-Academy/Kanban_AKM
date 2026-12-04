using Kanban_AKM.Controllers.Api;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Kanban_AKM.Tests.Kanban_AKM.Controllers.Api;

[TestClass]
public class TasksControllerTests
{
    [TestMethod]
    public async Task CreateTask_ServiceReturnsTask_ReturnsCreatedAtAction()
    {
        var taskService = new Mock<ITaskService>();
        var request = new CreateTaskDto(1, "Task", null, 0);
        var createdTask = new TaskDto(10, "Task", null, 0, DateTime.UtcNow, null);
        var cancellationToken = new CancellationTokenSource().Token;

        taskService
            .Setup(service => service.CreateAsync(request, cancellationToken))
            .ReturnsAsync(createdTask);

        var controller = new TasksController(taskService.Object);

        var result = await controller.CreateTask(request, cancellationToken);

        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreSame(createdTask, createdResult.Value);
        taskService.Verify(service => service.CreateAsync(request, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task CreateTask_ServiceReturnsNull_ReturnsBadRequest()
    {
        var taskService = new Mock<ITaskService>();
        var request = new CreateTaskDto(2, "Task", "Description", 1);
        var cancellationToken = new CancellationTokenSource().Token;

        taskService
            .Setup(service => service.CreateAsync(request, cancellationToken))
            .ReturnsAsync((TaskDto?)null);

        var controller = new TasksController(taskService.Object);

        var result = await controller.CreateTask(request, cancellationToken);

        Assert.IsInstanceOfType<BadRequestObjectResult>(result.Result);
        taskService.Verify(service => service.CreateAsync(request, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task GetTask_ServiceReturnsTask_ReturnsOkWithTask()
    {
        var taskService = new Mock<ITaskService>();
        var expected = new TaskDto(3, "Found", "Description", 2, DateTime.UtcNow, null);
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.GetTaskByIdAsync(expected.Id, cancellationToken)).ReturnsAsync(expected);
        var controller = new TasksController(taskService.Object);

        var result = await controller.GetTask(expected.Id, cancellationToken);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreSame(expected, okResult.Value);
        taskService.Verify(service => service.GetTaskByIdAsync(expected.Id, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task GetTask_ServiceReturnsNull_ReturnsNotFound()
    {
        var taskService = new Mock<ITaskService>();
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.GetTaskByIdAsync(4, cancellationToken)).ReturnsAsync((TaskDto?)null);
        var controller = new TasksController(taskService.Object);

        var result = await controller.GetTask(4, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        taskService.Verify(service => service.GetTaskByIdAsync(4, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task UpdateTask_BlankTitle_ReturnsBadRequestWithoutCallingService()
    {
        var taskService = new Mock<ITaskService>();
        var request = new UpdateTaskDto(5, "  \t", null, null, null, null);
        var cancellationToken = new CancellationTokenSource().Token;
        var controller = new TasksController(taskService.Object);

        var result = await controller.UpdateTask(5, request, cancellationToken);

        var badRequest = result as BadRequestObjectResult;
        Assert.IsNotNull(badRequest);
        Assert.AreEqual("Task title is required.", badRequest.Value);
        taskService.Verify(service => service.UpdateAsync(It.IsAny<long>(), It.IsAny<UpdateTaskDto>(), It.IsAny<CancellationToken>()), Times.Never);
        taskService.Verify(service => service.GetTaskByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateTask_InvalidPriority_ReturnsBadRequestWithoutCallingService()
    {
        var taskService = new Mock<ITaskService>();
        var request = new UpdateTaskDto(5, "Updated", null, 6, null, null);
        var cancellationToken = new CancellationTokenSource().Token;
        var controller = new TasksController(taskService.Object);

        var result = await controller.UpdateTask(5, request, cancellationToken);

        var badRequest = result as BadRequestObjectResult;
        Assert.IsNotNull(badRequest);
        Assert.AreEqual("Priority must be between 0 and 5.", badRequest.Value);
        taskService.Verify(service => service.UpdateAsync(It.IsAny<long>(), It.IsAny<UpdateTaskDto>(), It.IsAny<CancellationToken>()), Times.Never);
        taskService.Verify(service => service.GetTaskByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateTask_ServiceReturnsFalse_ReturnsNotFound()
    {
        var taskService = new Mock<ITaskService>();
        var request = new UpdateTaskDto(6, "Updated", null, null, null, null);
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.UpdateAsync(6, request, cancellationToken)).ReturnsAsync(false);
        var controller = new TasksController(taskService.Object);

        var result = await controller.UpdateTask(6, request, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result);
        taskService.Verify(service => service.UpdateAsync(6, request, cancellationToken), Times.Once);
        taskService.Verify(service => service.GetTaskByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateTask_ServiceUpdatesButTaskIsMissing_ReturnsNotFound()
    {
        var taskService = new Mock<ITaskService>();
        var request = new UpdateTaskDto(7, "Updated", null, null, null, null);
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.UpdateAsync(7, request, cancellationToken)).ReturnsAsync(true);
        taskService.Setup(service => service.GetTaskByIdAsync(7, cancellationToken)).ReturnsAsync((TaskDto?)null);
        var controller = new TasksController(taskService.Object);

        var result = await controller.UpdateTask(7, request, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result);
        taskService.Verify(service => service.UpdateAsync(7, request, cancellationToken), Times.Once);
        taskService.Verify(service => service.GetTaskByIdAsync(7, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task UpdateTask_ServiceUpdatesAndTaskExists_ReturnsOkWithTask()
    {
        var taskService = new Mock<ITaskService>();
        var request = new UpdateTaskDto(8, "Updated", null, null, null, null);
        var expected = new TaskDto(8, "Updated", null, 0, DateTime.UtcNow, null);
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.UpdateAsync(8, request, cancellationToken)).ReturnsAsync(true);
        taskService.Setup(service => service.GetTaskByIdAsync(8, cancellationToken)).ReturnsAsync(expected);
        var controller = new TasksController(taskService.Object);

        var result = await controller.UpdateTask(8, request, cancellationToken);

        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreSame(expected, okResult.Value);
        taskService.Verify(service => service.UpdateAsync(8, request, cancellationToken), Times.Once);
        taskService.Verify(service => service.GetTaskByIdAsync(8, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task MoveTask_InvalidRequest_ReturnsBadRequestWithoutCallingService()
    {
        var taskService = new Mock<ITaskService>();
        var request = new MoveTaskDto(0);
        var cancellationToken = new CancellationTokenSource().Token;
        var controller = new TasksController(taskService.Object);

        var result = await controller.MoveTask(0, request, cancellationToken);

        var badRequest = result.Result as BadRequestObjectResult;
        Assert.IsNotNull(badRequest);
        Assert.AreEqual("Task, target column or priority is invalid in its current form.", badRequest.Value);
        taskService.Verify(service => service.MoveAsync(It.IsAny<long>(), It.IsAny<MoveTaskDto>(), It.IsAny<CancellationToken>()), Times.Never);
        taskService.Verify(service => service.GetTaskByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task MoveTask_ServiceReturnsFalse_ReturnsNotFound()
    {
        var taskService = new Mock<ITaskService>();
        var request = new MoveTaskDto(2);
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.MoveAsync(9, request, cancellationToken)).ReturnsAsync(false);
        var controller = new TasksController(taskService.Object);

        var result = await controller.MoveTask(9, request, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        taskService.Verify(service => service.MoveAsync(9, request, cancellationToken), Times.Once);
        taskService.Verify(service => service.GetTaskByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task MoveTask_ServiceMovesButTaskIsMissing_ReturnsNotFound()
    {
        var taskService = new Mock<ITaskService>();
        var request = new MoveTaskDto(2);
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.MoveAsync(10, request, cancellationToken)).ReturnsAsync(true);
        taskService.Setup(service => service.GetTaskByIdAsync(10, cancellationToken)).ReturnsAsync((TaskDto?)null);
        var controller = new TasksController(taskService.Object);

        var result = await controller.MoveTask(10, request, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        taskService.Verify(service => service.MoveAsync(10, request, cancellationToken), Times.Once);
        taskService.Verify(service => service.GetTaskByIdAsync(10, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task MoveTask_ServiceMovesAndTaskExists_ReturnsOkWithTask()
    {
        var taskService = new Mock<ITaskService>();
        var request = new MoveTaskDto(2);
        var expected = new TaskDto(11, "Moved", null, 0, DateTime.UtcNow, null);
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.MoveAsync(11, request, cancellationToken)).ReturnsAsync(true);
        taskService.Setup(service => service.GetTaskByIdAsync(11, cancellationToken)).ReturnsAsync(expected);
        var controller = new TasksController(taskService.Object);

        var result = await controller.MoveTask(11, request, cancellationToken);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreSame(expected, okResult.Value);
        taskService.Verify(service => service.MoveAsync(11, request, cancellationToken), Times.Once);
        taskService.Verify(service => service.GetTaskByIdAsync(11, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task DeleteTask_ServiceReturnsTrue_ReturnsNoContent()
    {
        var taskService = new Mock<ITaskService>();
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.DeleteAsync(12, cancellationToken)).ReturnsAsync(true);
        var controller = new TasksController(taskService.Object);

        var result = await controller.DeleteTask(12, cancellationToken);

        Assert.IsInstanceOfType<NoContentResult>(result);
        taskService.Verify(service => service.DeleteAsync(12, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task DeleteTask_ServiceReturnsFalse_ReturnsNotFound()
    {
        var taskService = new Mock<ITaskService>();
        var cancellationToken = new CancellationTokenSource().Token;
        taskService.Setup(service => service.DeleteAsync(13, cancellationToken)).ReturnsAsync(false);
        var controller = new TasksController(taskService.Object);

        var result = await controller.DeleteTask(13, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result);
        taskService.Verify(service => service.DeleteAsync(13, cancellationToken), Times.Once);
    }
}
