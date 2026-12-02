using Kanban_AKM.Web.Controllers.Api;
using Kanban_AKM.Web.Models.DTOs.Columns;
using Kanban_AKM.Web.Models.DTOs.Tasks;
using Kanban_AKM.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Kanban_AKM.Tests.Controllers.Api;

[TestClass]
public class ColumnsControllerTests
{
    [TestMethod]
    public async Task CreateColumn_InvalidBoardId_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IColumnService>(MockBehavior.Loose);
        var controller = new ColumnsController(service.Object);
        var request = new CreateColumnDto("Backlog", 1);

        var result = await controller.CreateColumn(0, request, CancellationToken.None);

        var badRequest = result.Result as BadRequestObjectResult;
        Assert.IsNotNull(badRequest);
        Assert.AreEqual("Board ID must be greater than zero.", badRequest.Value);
        service.Verify(
            x => x.CreateAsync(It.IsAny<long>(), It.IsAny<CreateColumnDto>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestMethod]
    public async Task CreateColumn_ValidRequest_ReturnsCreatedAtActionAndCallsService()
    {
        var service = new Mock<IColumnService>();
        var request = new CreateColumnDto("Backlog", 1);
        var created = Column(7, "Backlog", 1);
        var cancellationToken = new CancellationTokenSource().Token;
        service.Setup(x => x.CreateAsync(3, request, cancellationToken)).ReturnsAsync(created);
        var controller = new ColumnsController(service.Object);

        var result = await controller.CreateColumn(3, request, cancellationToken);

        var action = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(action);
        Assert.AreEqual(nameof(ColumnsController.GetColumn), action.ActionName);
        Assert.AreEqual(created, action.Value);
        Assert.IsNotNull(action.RouteValues);
        Assert.AreEqual(3L, action.RouteValues["boardId"]);
        Assert.AreEqual(7L, action.RouteValues["columnId"]);
        service.Verify(x => x.CreateAsync(3, request, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task GetColumn_InvalidIds_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IColumnService>();
        var controller = new ColumnsController(service.Object);

        var result = await controller.GetColumn(1, 0, CancellationToken.None);

        var badRequest = result.Result as BadRequestObjectResult;
        Assert.IsNotNull(badRequest);
        Assert.AreEqual("Board and column IDs must be greater than zero.", badRequest.Value);
        service.Verify(x => x.GetColumnByIdAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task GetColumn_MissingColumn_ReturnsNotFound()
    {
        var service = new Mock<IColumnService>();
        service.Setup(x => x.GetColumnByIdAsync(2, 8, CancellationToken.None)).ReturnsAsync((ColumnDto?)null);
        var controller = new ColumnsController(service.Object);

        var result = await controller.GetColumn(2, 8, CancellationToken.None);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        service.Verify(x => x.GetColumnByIdAsync(2, 8, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task GetColumn_ExistingColumn_ReturnsOkWithColumn()
    {
        var service = new Mock<IColumnService>();
        var column = Column(8, "Doing", 2);
        service.Setup(x => x.GetColumnByIdAsync(2, 8, CancellationToken.None)).ReturnsAsync(column);
        var controller = new ColumnsController(service.Object);

        var result = await controller.GetColumn(2, 8, CancellationToken.None);

        var ok = result.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(column, ok.Value);
        service.Verify(x => x.GetColumnByIdAsync(2, 8, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task UpdateColumn_InvalidIds_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IColumnService>();
        var controller = new ColumnsController(service.Object);
        var request = new UpdateColumnDto("Updated");

        var result = await controller.UpdateColumn(0, 4, request, CancellationToken.None);

        Assert.AreEqual("Board and column IDs must be greater than zero.", ((BadRequestObjectResult)result.Result!).Value);
        service.Verify(x => x.UpdateAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<UpdateColumnDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateColumn_WhitespaceTitle_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IColumnService>();
        var controller = new ColumnsController(service.Object);

        var result = await controller.UpdateColumn(1, 4, new UpdateColumnDto("  "), CancellationToken.None);

        Assert.AreEqual("Column title is required.", ((BadRequestObjectResult)result.Result!).Value);
        service.Verify(x => x.UpdateAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<UpdateColumnDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateColumn_MissingColumn_ReturnsNotFound()
    {
        var service = new Mock<IColumnService>();
        var request = new UpdateColumnDto("Updated");
        service.Setup(x => x.UpdateAsync(1, 4, request, CancellationToken.None)).ReturnsAsync((ColumnDto?)null);
        var controller = new ColumnsController(service.Object);

        var result = await controller.UpdateColumn(1, 4, request, CancellationToken.None);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        service.Verify(x => x.UpdateAsync(1, 4, request, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task UpdateColumn_ExistingColumn_ReturnsOkWithColumn()
    {
        var service = new Mock<IColumnService>();
        var request = new UpdateColumnDto("Updated");
        var column = Column(4, "Updated", 1);
        service.Setup(x => x.UpdateAsync(1, 4, request, CancellationToken.None)).ReturnsAsync(column);
        var controller = new ColumnsController(service.Object);

        var result = await controller.UpdateColumn(1, 4, request, CancellationToken.None);

        Assert.AreEqual(column, ((OkObjectResult)result.Result!).Value);
        service.Verify(x => x.UpdateAsync(1, 4, request, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task MoveColumn_InvalidIds_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IColumnService>();
        var controller = new ColumnsController(service.Object);
        var request = new MoveColumnDto(2);

        var result = await controller.MoveColumn(1, 0, request, CancellationToken.None);

        Assert.AreEqual("Board and column IDs must be greater than zero.", ((BadRequestObjectResult)result.Result!).Value);
        service.Verify(x => x.MoveAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<MoveColumnDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task MoveColumn_InvalidTargetPosition_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IColumnService>();
        var controller = new ColumnsController(service.Object);

        var result = await controller.MoveColumn(1, 2, new MoveColumnDto(0), CancellationToken.None);

        Assert.AreEqual("Target position is invalid.", ((BadRequestObjectResult)result.Result!).Value);
        service.Verify(x => x.MoveAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<MoveColumnDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task MoveColumn_MissingColumn_ReturnsNotFound()
    {
        var service = new Mock<IColumnService>();
        var request = new MoveColumnDto(3);
        service.Setup(x => x.MoveAsync(1, 2, request, CancellationToken.None)).ReturnsAsync((ColumnDto?)null);
        var controller = new ColumnsController(service.Object);

        var result = await controller.MoveColumn(1, 2, request, CancellationToken.None);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        service.Verify(x => x.MoveAsync(1, 2, request, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task MoveColumn_ExistingColumn_ReturnsOkWithColumn()
    {
        var service = new Mock<IColumnService>();
        var request = new MoveColumnDto(3);
        var column = Column(2, "Moved", 3);
        service.Setup(x => x.MoveAsync(1, 2, request, CancellationToken.None)).ReturnsAsync(column);
        var controller = new ColumnsController(service.Object);

        var result = await controller.MoveColumn(1, 2, request, CancellationToken.None);

        Assert.AreEqual(column, ((OkObjectResult)result.Result!).Value);
        service.Verify(x => x.MoveAsync(1, 2, request, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task DeleteColumn_InvalidIds_ReturnsBadRequestAndDoesNotCallService()
    {
        var service = new Mock<IColumnService>();
        var controller = new ColumnsController(service.Object);

        var result = await controller.DeleteColumn(0, 3, CancellationToken.None);

        Assert.AreEqual("Board and column IDs must be greater than zero.", ((BadRequestObjectResult)result).Value);
        service.Verify(x => x.DeleteAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task DeleteColumn_DeletedResult_ReturnsNoContent()
    {
        var service = new Mock<IColumnService>();
        service.Setup(x => x.DeleteAsync(1, 3, CancellationToken.None)).ReturnsAsync(ColumnDeleteResult.Deleted);
        var controller = new ColumnsController(service.Object);

        var result = await controller.DeleteColumn(1, 3, CancellationToken.None);

        Assert.IsInstanceOfType<NoContentResult>(result);
        service.Verify(x => x.DeleteAsync(1, 3, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task DeleteColumn_NotFoundResult_ReturnsNotFound()
    {
        var service = new Mock<IColumnService>();
        service.Setup(x => x.DeleteAsync(1, 3, CancellationToken.None)).ReturnsAsync(ColumnDeleteResult.NotFound);
        var controller = new ColumnsController(service.Object);

        var result = await controller.DeleteColumn(1, 3, CancellationToken.None);

        Assert.IsInstanceOfType<NotFoundResult>(result);
        service.Verify(x => x.DeleteAsync(1, 3, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task DeleteColumn_ContainsTasksResult_ReturnsConflict()
    {
        var service = new Mock<IColumnService>();
        service.Setup(x => x.DeleteAsync(1, 3, CancellationToken.None)).ReturnsAsync(ColumnDeleteResult.ContainsTasks);
        var controller = new ColumnsController(service.Object);

        var result = await controller.DeleteColumn(1, 3, CancellationToken.None);

        var conflict = result as ConflictObjectResult;
        Assert.IsNotNull(conflict);
        Assert.AreEqual("The column must be empty before it can be deleted.", conflict.Value);
        service.Verify(x => x.DeleteAsync(1, 3, CancellationToken.None), Times.Once);
    }

    [TestMethod]
    public async Task DeleteColumn_UnexpectedResult_ReturnsProblem()
    {
        var service = new Mock<IColumnService>();
        service.Setup(x => x.DeleteAsync(1, 3, CancellationToken.None)).ReturnsAsync((ColumnDeleteResult)99);
        var controller = new ColumnsController(service.Object);

        var result = await controller.DeleteColumn(1, 3, CancellationToken.None);

        var problem = result as ObjectResult;
        Assert.IsNotNull(problem);
        Assert.AreEqual(500, problem.StatusCode);
        service.Verify(x => x.DeleteAsync(1, 3, CancellationToken.None), Times.Once);
    }

    private static ColumnDto Column(long id, string title, int position)
    {
        return new ColumnDto(id, title, position, Array.Empty<TaskDto>());
    }
}
