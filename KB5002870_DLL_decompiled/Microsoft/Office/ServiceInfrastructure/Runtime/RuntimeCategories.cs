using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

namespace Microsoft.Office.ServiceInfrastructure.Runtime;

[Export(typeof(IOsiUlsCategoriesDefinition))]
[Export(typeof(Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings))]
[GeneratedCode("otools/inc/osi/OsiUlsCategories.xslt", "16.0.0.0")]
public class RuntimeCategories : AOsiUlsCategoriesDefinition
{
	public static class Products
	{
		public static readonly OsiUlsProduct RuntimeTestProduct = new OsiUlsProduct("RuntimeTestProduct", "Runtime Test Product");

		public static readonly OsiUlsProduct ServiceUsageDataProduct = new OsiUlsProduct("ServiceUsageDataProduct", "Service Usage Data Product");

		public static readonly OsiUlsProduct WebApiHelpers = new OsiUlsProduct("WebApiHelpers", "OSI Web API Helpers");
	}

	public static readonly OsiUlsCategory RuntimeTest = new OsiUlsCategory("RuntimeTest", "Runtime Test", Products.RuntimeTestProduct, 1u);

	public static readonly OsiUlsCategory ServiceUsageData = new OsiUlsCategory("ServiceUsageData", "Service Usage Data", Products.ServiceUsageDataProduct, 1u);

	public static readonly OsiUlsCategory UnhandledExceptionLogging = new OsiUlsCategory("UnhandledExceptionLogging", "Unhandled Exception Logging", Products.WebApiHelpers, 1u);

	public static readonly OsiUlsCategory WebApiTracing = new OsiUlsCategory("WebApiTracing", "WebAPI Tracing", Products.WebApiHelpers, 2u);

	public override IEnumerable<OsiUlsCategory> DefinedUlsCategories => EnumerateUlsCategories();

	private IEnumerable<OsiUlsCategory> EnumerateUlsCategories()
	{
		yield return RuntimeTest;
		yield return ServiceUsageData;
		yield return UnhandledExceptionLogging;
		yield return WebApiTracing;
	}
}
