using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace WebAppLab.WebRazor.Services;


public interface IRazorViewToStringRenderer
{
    Task<string> RenderViewToStringAsync<TModel>(
        string viewName,
        TModel model,
        HttpContext httpContext,
        ViewDataDictionary? viewData = null);
}


public class RazorViewToStringRenderer : IRazorViewToStringRenderer
{
    private readonly ICompositeViewEngine _viewEngine;
    private readonly ITempDataProvider _tempDataProvider;
    private readonly IServiceProvider _serviceProvider;
    private readonly IUrlHelperFactory _urlHelperFactory;

    public RazorViewToStringRenderer(
        ICompositeViewEngine viewEngine,
        ITempDataProvider tempDataProvider,
        IServiceProvider serviceProvider,
        IUrlHelperFactory urlHelperFactory)
    {
        _viewEngine = viewEngine;
        _tempDataProvider = tempDataProvider;
        _serviceProvider = serviceProvider;
        _urlHelperFactory = urlHelperFactory;
    }

    public async Task<string> RenderViewToStringAsync<TModel>(
        string viewName,
        TModel model,
        HttpContext httpContext, 
        ViewDataDictionary? viewData = null)
    {
        if (httpContext.RequestServices == null)
        {
            httpContext.RequestServices = _serviceProvider;
        }

        var routeData = httpContext.GetRouteData() ?? new RouteData();
        if (!routeData.Routers.Any()) // Add dummy router only if none exist
        {
            routeData.Routers.Add(new RouteCollection());
        }

        var actionContext = new ActionContext(httpContext, routeData, new ActionDescriptor());

        var viewResult = _viewEngine.FindView(actionContext, viewName, false);
        if (viewResult.View == null)
        {
            throw new ArgumentNullException($"{viewName} does not match any available view");
        }

        var finalViewData = viewData ?? new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
        finalViewData.Model = model;

        var tempData = new TempDataDictionary(actionContext.HttpContext, _tempDataProvider);

        using var output = new StringWriter();
        var viewContext = new ViewContext(
            actionContext,
            viewResult.View,
            finalViewData,
            tempData,
            output,
            new HtmlHelperOptions()
        );

        var urlHelper = _urlHelperFactory.GetUrlHelper(actionContext);
        viewContext.HttpContext.Items[typeof(IUrlHelper)] = urlHelper;

        await viewResult.View.RenderAsync(viewContext);
        return output.ToString();
    }
}