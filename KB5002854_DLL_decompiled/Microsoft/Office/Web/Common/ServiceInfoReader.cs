using System;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.Office.Web.Common.XsdTypes;

namespace Microsoft.Office.Web.Common;

public static class ServiceInfoReader
{
	public static ServiceInfo ReadServiceInfo(string serviceInfoXml)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings
		{
			ConformanceLevel = ConformanceLevel.Document,
			IgnoreWhitespace = true,
			IgnoreComments = true
		};
		XmlSchema schema;
		using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream("ServiceInstanceFileReader.ServiceInfoSchema.xsd"))
		{
			using XmlReader reader = XmlReader.Create(input, xmlReaderSettings);
			schema = XmlSchema.Read(reader, null);
		}
		xmlReaderSettings.Schemas.Add(schema);
		xmlReaderSettings.ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings | XmlSchemaValidationFlags.ProcessIdentityConstraints;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.CloseInput = true;
		try
		{
			using Stream input2 = File.OpenRead(serviceInfoXml);
			using XmlReader xmlReader = XmlReader.Create(input2, xmlReaderSettings);
			return (ServiceInfo)new XmlSerializer(typeof(ServiceInfo)).Deserialize(xmlReader);
		}
		catch (DirectoryNotFoundException innerException)
		{
			throw new OfficeServiceException("The directory where the service info XML file should exist does not exist.", innerException);
		}
		catch (UnauthorizedAccessException innerException2)
		{
			throw new OfficeServiceException("The service info XML file exists but could not be access.", innerException2);
		}
		catch (FileNotFoundException innerException3)
		{
			throw new OfficeServiceException("The service info XML file does not exist.", innerException3);
		}
	}
}
