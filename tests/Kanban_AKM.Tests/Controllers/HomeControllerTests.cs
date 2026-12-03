using Kanban_AKM.Controllers;
using Kanban_AKM.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kanban_AKM.Tests.Controllers;

[TestClass]
public class HomeControllerTests
{
    [TestMethod]
    public void Index_ReturnsDefaultView()
    {
        var result = new HomeController().Index();

        var view = result as ViewResult;
        Assert.IsNotNull(view);
        Assert.IsNull(view.ViewName);
    }

    [TestMethod]
    public void Privacy_ReturnsDefaultView()
    {
        var result = new HomeController().Privacy();

        var view = result as ViewResult;
        Assert.IsNotNull(view);
        Assert.IsNull(view.ViewName);
    }

    [TestMethod]
    public void Error_UsesHttpContextTraceIdentifierWhenActivityIsUnavailable()
    {
        var controller = new HomeController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    TraceIdentifier = "request-123"
                }
            }
        };

        var result = controller.Error();

        var view = result as ViewResult;
        Assert.IsNotNull(view);
        var model = view.Model as ErrorViewModel;
        Assert.IsNotNull(model);
        Assert.AreEqual("request-123", model.RequestId);
    }
}
