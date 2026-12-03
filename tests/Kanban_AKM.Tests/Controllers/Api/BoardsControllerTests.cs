using Kanban_AKM.Web.Controllers.Api;
using Kanban_AKM.Web.Models.DTOs.Boards;
using Kanban_AKM.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Kanban_AKM.Tests.Controllers.Api;

[TestClass]
public class BoardsControllerTests
{
    [TestMethod]
    public async Task CreateBoard_ServiceReturnsTrue_ReturnsNoContentAndPassesArguments()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var request = new CreateBoardDto("Board", "Description", 7, []);
        using var cancellationSource = new CancellationTokenSource();
        var cancellationToken = cancellationSource.Token;
        boardService
            .Setup(service => service.CreateAsync(request, cancellationToken))
            .ReturnsAsync(true);

        var result = await controller.CreateBoard(request, cancellationToken);

        Assert.IsInstanceOfType<NoContentResult>(result);
        boardService.Verify(service => service.CreateAsync(request, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task CreateBoard_ServiceReturnsFalse_ReturnsBadRequest()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var request = new CreateBoardDto("Board", null, 7, []);
        var cancellationToken = new CancellationTokenSource().Token;
        boardService
            .Setup(service => service.CreateAsync(request, cancellationToken))
            .ReturnsAsync(false);

        var result = await controller.CreateBoard(request, cancellationToken);

        Assert.IsInstanceOfType<BadRequestResult>(result);
        boardService.Verify(service => service.CreateAsync(request, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task GetBoard_ServiceReturnsBoard_ReturnsOkWithBoard()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var board = new BoardDto(12, "Board", "Description", []);
        var cancellationToken = new CancellationTokenSource().Token;
        boardService
            .Setup(service => service.GetBoardByIdAsync(12, cancellationToken))
            .ReturnsAsync(board);

        var result = await controller.GetBoard(12, cancellationToken);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(board, okResult.Value);
        boardService.Verify(service => service.GetBoardByIdAsync(12, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task GetBoard_ServiceReturnsNull_ReturnsNotFound()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var cancellationToken = new CancellationTokenSource().Token;
        boardService
            .Setup(service => service.GetBoardByIdAsync(12, cancellationToken))
            .ReturnsAsync((BoardDto?)null);

        var result = await controller.GetBoard(12, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
        boardService.Verify(service => service.GetBoardByIdAsync(12, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task UpdateBoard_ServiceReturnsTrue_ReturnsNoContentAndPassesArguments()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var request = new UpdateBoardDto(99, "Updated", null, []);
        var cancellationToken = new CancellationTokenSource().Token;
        boardService
            .Setup(service => service.UpdateAsync(12, request, cancellationToken))
            .ReturnsAsync(true);

        var result = await controller.UpdateBoard(12, request, cancellationToken);

        Assert.IsInstanceOfType<NoContentResult>(result);
        boardService.Verify(service => service.UpdateAsync(12, request, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task UpdateBoard_ServiceReturnsFalse_ReturnsBadRequest()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var request = new UpdateBoardDto(99, null, "Updated", []);
        var cancellationToken = new CancellationTokenSource().Token;
        boardService
            .Setup(service => service.UpdateAsync(12, request, cancellationToken))
            .ReturnsAsync(false);

        var result = await controller.UpdateBoard(12, request, cancellationToken);

        Assert.IsInstanceOfType<BadRequestResult>(result);
        boardService.Verify(service => service.UpdateAsync(12, request, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task DeleteBoard_ServiceReturnsTrue_ReturnsNoContentWithRouteId()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var request = new DeleteBoardDto(4, 7);
        var expectedRequest = request with { Id = 12 };
        var cancellationToken = new CancellationTokenSource().Token;
        boardService
            .Setup(service => service.DeleteAsync(expectedRequest, cancellationToken))
            .ReturnsAsync(true);

        var result = await controller.DeleteBoard(12, request, cancellationToken);

        Assert.IsInstanceOfType<NoContentResult>(result);
        boardService.Verify(service => service.DeleteAsync(expectedRequest, cancellationToken), Times.Once);
    }

    [TestMethod]
    public async Task DeleteBoard_ServiceReturnsFalse_ReturnsNotFoundWithRouteId()
    {
        var boardService = new Mock<IBoardService>();
        var controller = new BoardsController(boardService.Object);
        var request = new DeleteBoardDto(4, 7);
        var expectedRequest = request with { Id = 12 };
        var cancellationToken = new CancellationTokenSource().Token;
        boardService
            .Setup(service => service.DeleteAsync(expectedRequest, cancellationToken))
            .ReturnsAsync(false);

        var result = await controller.DeleteBoard(12, request, cancellationToken);

        Assert.IsInstanceOfType<NotFoundResult>(result);
        boardService.Verify(service => service.DeleteAsync(expectedRequest, cancellationToken), Times.Once);
    }
}
