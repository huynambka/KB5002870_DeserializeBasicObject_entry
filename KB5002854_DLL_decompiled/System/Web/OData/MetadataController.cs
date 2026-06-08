using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Builder;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Csdl;

namespace System.Web.OData;

public class MetadataController : ODataController
{
	private static readonly Version _defaultEdmxVersion = new Version(4, 0);

	public IEdmModel GetMetadata()
	{
		return GetModel();
	}

	public ODataServiceDocument GetServiceDocument()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		IEdmModel model = GetModel();
		ODataServiceDocument val = new ODataServiceDocument();
		IEdmEntityContainer entityContainer = model.EntityContainer;
		val.EntitySets = from e in ExtensionMethods.EntitySets(entityContainer)
			select GetODataEntitySetInfo(model.GetNavigationSourceUrl((IEdmNavigationSource)(object)e).ToString(), ((IEdmNamedElement)e).Name);
		IEnumerable<IEdmSingleton> source = entityContainer.Elements.OfType<IEdmSingleton>();
		val.Singletons = source.Select((IEdmSingleton e) => GetODataSingletonInfo(model.GetNavigationSourceUrl((IEdmNavigationSource)(object)e).ToString(), ((IEdmNamedElement)e).Name));
		IEnumerable<IEdmFunctionImport> source2 = from f in entityContainer.Elements.OfType<IEdmFunctionImport>()
			where !((IEdmOperation)f.Function).Parameters.Any() && f.IncludeInServiceDocument
			select f;
		val.FunctionImports = from f in source2.Distinct(new FunctionImportComparer())
			select GetODataFunctionImportInfo(((IEdmNamedElement)f).Name);
		return val;
	}

	private static ODataEntitySetInfo GetODataEntitySetInfo(string url, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ODataEntitySetInfo val = new ODataEntitySetInfo();
		((ODataServiceDocumentElement)val).Name = name;
		((ODataServiceDocumentElement)val).Url = new Uri(url, UriKind.Relative);
		return val;
	}

	private static ODataSingletonInfo GetODataSingletonInfo(string url, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ODataSingletonInfo val = new ODataSingletonInfo();
		((ODataServiceDocumentElement)val).Name = name;
		((ODataServiceDocumentElement)val).Url = new Uri(url, UriKind.Relative);
		return val;
	}

	private static ODataFunctionImportInfo GetODataFunctionImportInfo(string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ODataFunctionImportInfo val = new ODataFunctionImportInfo();
		((ODataServiceDocumentElement)val).Name = name;
		((ODataServiceDocumentElement)val).Url = new Uri(name, UriKind.Relative);
		return val;
	}

	private IEdmModel GetModel()
	{
		IEdmModel model = ((ApiController)this).Request.GetModel();
		if (model == null)
		{
			throw Error.InvalidOperation(SRResources.RequestMustHaveModel);
		}
		SerializationExtensionMethods.SetEdmxVersion(model, _defaultEdmxVersion);
		return model;
	}
}
