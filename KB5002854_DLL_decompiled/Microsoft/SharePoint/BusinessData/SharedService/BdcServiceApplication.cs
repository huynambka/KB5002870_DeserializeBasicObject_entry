using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[Guid("BD3EE366-F3FD-4eb0-AD9A-6F7261740869")]
[IisWebServiceApplicationBackupBehavior]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class BdcServiceApplication : SPIisWebServiceApplication, IBdcServiceApplication
{
	private delegate T ExecuteDelegate<T>();

	private enum FetchingDataMode
	{
		All,
		MigratedTenantsOnly,
		MinDBTenantsOnly,
		NonMigratedTenantsOnly,
		ServiceDBTenantsOnly
	}

	private const string validationModelHelperXml = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>";

	private const string validationResourceHelperXml = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>";

	private const string slicedXmlSchema = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Model\" type =\"bdc:Model\"/>\r\n  <xs:complexType name=\"Model\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"LobSystems\" type=\"bdc:LobSystems\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystems\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystem\" type=\"bdc:LobSystem\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"MetadataObject\" abstract=\"true\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayNames\" type=\"bdc:LocalizedDisplayNames\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"LocalizedDisplayNameLCIDKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@LCID\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"Properties\" type=\"bdc:Properties\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"PropertyNameKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"DefaultDisplayName\" type=\"bdc:NameString\"/>\r\n    <xs:attribute name=\"IsCached\" type=\"xs:boolean\" default=\"true\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"IndividuallySecurableMetadataObject\" abstract=\"true\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AccessControlList\" type=\"bdc:AccessControlList\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayNames\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayName\" type=\"bdc:LocalizedDisplayName\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayName\" mixed=\"true\">\r\n    <xs:attribute name=\"LCID\" type=\"xs:integer\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystem\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Proxy\" type=\"xs:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name=\"LobSystemInstances\" type=\"bdc:LobSystemInstances\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Entities\" type=\"bdc:Entities\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"EntityNameNamespaceVersionKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n              <xs:field xpath=\"@Namespace\"/>\r\n              <xs:field xpath=\"@Version\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Type\" type=\"bdc:LobSystemType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"LobSystemType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Database\"/>\r\n      <xs:enumeration value=\"DotNetAssembly\"/>\r\n      <xs:enumeration value=\"Wcf\"/>\r\n      <xs:enumeration value=\"WebService\"/>\r\n      <xs:enumeration value=\"Custom\"/>\r\n      <xs:enumeration value=\"OData\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"LobSystemInstances\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystemInstance\" type=\"bdc:LobSystemInstance\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystemInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\"/>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Entities\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Entity\" type=\"bdc:Entity\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"MethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"Entity\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Identifiers\" type=\"bdc:Identifiers\" minOccurs=\"0\">\r\n            <xs:unique name=\"IdentifierNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Methods\" type=\"bdc:Methods\" minOccurs=\"0\">\r\n            <xs:unique name=\"MethodNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"AssociationGroups\" type=\"bdc:AssociationGroups\" minOccurs=\"0\">\r\n            <xs:unique name=\"AssociationGroupNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Actions\" type=\"bdc:Actions\" minOccurs=\"0\">\r\n            <xs:unique name=\"ActionNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n        <xs:attribute name=\"Version\" type=\"bdc:VersionString\" use=\"required\"/>\r\n        <xs:attribute name=\"EstimatedInstanceCount\" type=\"bdc:InstanceCount\" default=\"10000\"/>\r\n        <xs:attribute name=\"DefaultOperationMode\" type=\"bdc:OperationModeType\" default=\"Default\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"OperationModeType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Online\"/>\r\n      <xs:enumeration value=\"Cached\"/>\r\n      <xs:enumeration value=\"Offline\"/>\r\n      <xs:enumeration value=\"Default\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"AssociationGroups\">\r\n    <xs:sequence>\r\n      <xs:element name =\"AssociationGroup\" type=\"bdc:AssociationGroup\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"AssociationReferenceAssociationNameEntityNameEntityNamespaceKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@EntityNamespace\"/>\r\n          <xs:field xpath=\"@EntityName\"/>\r\n          <xs:field xpath=\"@AssociationName\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"AssociationGroup\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AssociationReference\" type=\"bdc:AssociationReference\" minOccurs=\"1\" maxOccurs=\"unbounded\" />\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"AssociationReference\">\r\n    <xs:attribute name=\"EntityNamespace\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"EntityName\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"AssociationName\" type=\"bdc:NameString\" use=\"required\" />\r\n    <xs:attribute name=\"Reverse\" type=\"xs:boolean\" use=\"optional\" default=\"false\" />\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifiers\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Identifier\" type=\"bdc:Identifier\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifier\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:IdentifierType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"IdentifierType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"System.Boolean\"/>\r\n      <xs:enumeration value=\"System.Byte\"/>\r\n      <xs:enumeration value=\"System.Char\"/>\r\n      <xs:enumeration value=\"System.DateTime\"/>\r\n      <xs:enumeration value=\"System.Decimal\"/>\r\n      <xs:enumeration value=\"System.Double\"/>\r\n      <xs:enumeration value=\"System.Guid\"/>\r\n      <xs:enumeration value=\"System.Int16\"/>\r\n      <xs:enumeration value=\"System.Int32\"/>\r\n      <xs:enumeration value=\"System.Int64\"/>\r\n      <xs:enumeration value=\"System.SByte\"/>\r\n      <xs:enumeration value=\"System.Single\"/>\r\n      <xs:enumeration value=\"System.String\"/>\r\n      <xs:enumeration value=\"System.TimeSpan\"/>\r\n      <xs:enumeration value=\"System.UInt16\"/>\r\n      <xs:enumeration value=\"System.UInt32\"/>\r\n      <xs:enumeration value=\"System.UInt64\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Methods\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Method\" type=\"bdc:Method\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:key name=\"ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:Parameter\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"ParameterNameRef\" refer=\"bdc:ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@ReturnParameterName\"/>\r\n        </xs:keyref>\r\n        <xs:key name=\"MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"DefaultValueMethodInstanceNameRef\" refer=\"bdc:MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:DefaultValue\"/>\r\n          <xs:field xpath=\"@MethodInstanceName\"/>\r\n        </xs:keyref>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Method\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"FilterDescriptors\" type=\"bdc:FilterDescriptors\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"FilterDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Parameters\" type=\"bdc:Parameters\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name =\"MethodInstances\" type=\"bdc:MethodInstances\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"IsStatic\" type=\"xs:boolean\" default=\"true\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptors\">\r\n    <xs:sequence>\r\n      <xs:element name=\"FilterDescriptor\" type=\"bdc:FilterDescriptor\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:FilterDescriptorType\" use=\"required\"/>\r\n        <xs:attribute name=\"FilterField\" type=\"bdc:NameString\" use=\"optional\" />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"FilterDescriptorType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Limit\"/>\r\n      <xs:enumeration value=\"PageNumber\"/>\r\n      <xs:enumeration value=\"Wildcard\"/>\r\n      <xs:enumeration value=\"UserContext\"/>\r\n      <xs:enumeration value=\"UserCulture\"/>\r\n      <xs:enumeration value=\"Username\"/>\r\n      <xs:enumeration value=\"Password\"/>\r\n      <xs:enumeration value=\"LastId\"/>\r\n      <xs:enumeration value=\"SsoTicket\"/>\r\n      <xs:enumeration value=\"UserProfile\"/>\r\n      <xs:enumeration value=\"Comparison\"/>\r\n      <xs:enumeration value=\"Timestamp\"/>\r\n      <xs:enumeration value=\"Input\"/>\r\n      <xs:enumeration value=\"Output\"/>\r\n      <xs:enumeration value=\"InputOutput\"/>\r\n      <xs:enumeration value=\"Batching\"/>\r\n      <xs:enumeration value=\"BatchingTermination\"/>\r\n      <xs:enumeration value=\"ActivityId\"/>\r\n      <xs:enumeration value=\"Sorting\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n\r\n  <xs:complexType name=\"MethodInstances\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"Association\" type=\"bdc:Association\">\r\n        <xs:unique name=\"SourceEntityNameNamespaceKey\">\r\n          <xs:selector xpath=\"bdc:SourceEntity\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Namespace\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"MethodInstance\" type=\"bdc:MethodInstance\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"MethodInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:MethodInstanceType\" use=\"required\"/>\r\n        <xs:attribute name=\"Default\" type=\"xs:boolean\" use=\"optional\" default=\"false\"/>\r\n        <xs:attribute name=\"ReturnParameterName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorLevel\" type=\"bdc:ReturnTypeDescriptorLevel\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorPath\" type=\"xs:string\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"MethodInstanceType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Finder\"/>\r\n      <xs:enumeration value=\"SpecificFinder\"/>\r\n      <xs:enumeration value=\"GenericInvoker\"/>\r\n      <xs:enumeration value=\"IdEnumerator\"/>\r\n      <xs:enumeration value=\"ChangedIdEnumerator\"/>\r\n      <xs:enumeration value=\"DeletedIdEnumerator\"/>\r\n      <xs:enumeration value=\"Scalar\"/>\r\n      <xs:enumeration value=\"AccessChecker\"/>\r\n      <xs:enumeration value=\"AssociationNavigator\" />\r\n      <xs:enumeration value=\"Associator\" />\r\n      <xs:enumeration value=\"Disassociator\" />\r\n      <xs:enumeration value=\"Creator\"/>\r\n      <xs:enumeration value=\"Deleter\"/>\r\n      <xs:enumeration value=\"Updater\"/>\r\n      <xs:enumeration value=\"StreamAccessor\"/>\r\n      <xs:enumeration value=\"BinarySecurityDescriptorAccessor\"/>\r\n      <xs:enumeration value=\"BulkSpecificFinder\"/>\r\n      <xs:enumeration value=\"BulkAssociatedIdEnumerator\" />\r\n      <xs:enumeration value=\"BulkAssociationNavigator\" />\r\n      <xs:enumeration value=\"BulkIdEnumerator\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Parameters\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Parameter\" type=\"bdc:Parameter\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Parameter\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"TypeDescriptor\" type=\"bdc:TypeDescriptor\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Direction\" type=\"bdc:ParameterDirection\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"ParameterDirection\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"In\"/>\r\n      <xs:enumeration value=\"Out\"/>\r\n      <xs:enumeration value=\"InOut\"/>\r\n      <xs:enumeration value=\"Return\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"TypeDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Interpretation\" type=\"bdc:Interpretation\" minOccurs=\"0\"/>\r\n          <xs:element name=\"DefaultValues\" type=\"bdc:DefaultValues\" minOccurs=\"0\">\r\n            <xs:unique name=\"DefaultValueMethodInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@MethodInstanceName\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"TypeDescriptors\" type=\"bdc:TypeDescriptors\" minOccurs=\"0\">\r\n            <xs:unique name=\"TypeDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"AssociatedFilter\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsCollection\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReadOnly\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"CreatorField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"UpdaterField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"PreUpdaterField\" type =\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"Significant\" type=\"xs:boolean\" default=\"true\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsSortInput\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValues\">\r\n    <xs:sequence>\r\n      <xs:element name=\"DefaultValue\" type=\"bdc:DefaultValue\" minOccurs=\"1\" maxOccurs=\"unbounded\" nillable=\"true\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValue\" mixed=\"true\">\r\n    <xs:attribute name=\"MethodInstanceName\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Type\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Interpretation\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"ConvertType\" type=\"bdc:ConvertType\" />\r\n      <xs:element name=\"NormalizeDateTime\" type=\"bdc:NormalizeDateTime\" />\r\n      <xs:element name=\"NormalizeString\" type=\"bdc:NormalizeString\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"ConvertType\">\r\n    <xs:attribute name=\"LOBType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"BDCType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"LOBLocale\" type=\"bdc:TypeNameString\" use=\"optional\" />\r\n  </xs:complexType>\r\n\r\n  <xs:simpleType name=\"StringNormalizeMode\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"NoChange\" />\r\n      <xs:enumeration value=\"NormalizeToEmptyString\" />\r\n      <xs:enumeration value=\"NormalizeToNull\" />\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  \r\n  <xs:complexType name=\"NormalizeString\">\r\n    <xs:attribute name=\"FromLOB\" type=\"bdc:StringNormalizeMode\" use=\"required\" />\r\n    <xs:attribute name=\"ToLOB\" type=\"bdc:StringNormalizeMode\" use=\"required\" />\r\n  </xs:complexType>\r\n\r\n\r\n  <xs:simpleType name=\"LobDateTimeMode\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"UTC\" />\r\n      <xs:enumeration value=\"Local\" />\r\n      <xs:enumeration value=\"Unspecified\" />\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n\r\n  <xs:complexType name=\"NormalizeDateTime\">\r\n    <xs:attribute name=\"LobDateTimeMode\" type=\"bdc:LobDateTimeMode\" use=\"required\" />\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"TypeDescriptors\">\r\n    <xs:sequence>\r\n      <xs:element name=\"TypeDescriptor\" type=\"bdc:TypeDescriptor\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Actions\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Action\" type=\"bdc:Action\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Action\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"ActionParameters\" type=\"bdc:ActionParameters\" minOccurs=\"0\">\r\n            <xs:unique name=\"ActionParameterNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n            <xs:unique name=\"ActionParameterIndexKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Index\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Position\" type=\"bdc:ActionPosition\" use=\"required\"/>\r\n        <xs:attribute name=\"IsOpenedInNewWindow\" type=\"xs:boolean\" default=\"false\"/>\r\n        <xs:attribute name=\"Url\" type=\"bdc:UrlString\" use=\"required\"/>\r\n        <xs:attribute name=\"ImageUrl\" type=\"bdc:UrlString\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"ActionParameters\">\r\n    <xs:sequence>\r\n      <xs:element name=\"ActionParameter\" type=\"bdc:ActionParameter\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"ActionParameter\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"Index\" type=\"bdc:Ordinal\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Association\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MethodInstance\">\r\n        <xs:sequence>\r\n          <xs:element name=\"SourceEntity\" type=\"bdc:SourceEntity\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n          <xs:element name=\"DestinationEntity\" type=\"bdc:DestinationEntity\" minOccurs=\"1\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"SourceEntity\">\r\n    <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DestinationEntity\">\r\n    <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Property\" mixed=\"true\">\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Type\" type=\"bdc:TypeNameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Properties\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Property\" type=\"bdc:Property\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"Ordinal\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"0\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"InstanceCount\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"0\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"ReturnTypeDescriptorLevel\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"0\"/>\r\n      <xs:maxInclusive value=\"29\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"ActionPosition\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"1\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"AccessControlList\">\r\n    <xs:sequence>\r\n      <xs:element name=\"AccessControlEntry\" type=\"bdc:AccessControlEntry\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"AccessControlEntry\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Right\" type=\"bdc:Right\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"Principal\" type=\"xs:string\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Right\">\r\n    <xs:attribute name=\"BdcRight\" type=\"bdc:BdcRightName\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"BdcRightName\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"None\"/>\r\n      <xs:enumeration value=\"Execute\"/>\r\n      <xs:enumeration value=\"Edit\"/>\r\n      <xs:enumeration value=\"SetPermissions\"/>\r\n      <xs:enumeration value=\"SelectableInClients\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"NameString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"255\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"TypeDescriptorTypeNameString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"255\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"TypeNameString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"255\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"UrlString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"2080\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"VersionString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:pattern value=\"[0-9]+(\\.[0-9]+){1,3}\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n</xs:schema>\r\n";

	private const string slicedValidationHelperXml = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n</xs:schema>";

	[Persisted]
	private BdcServiceDatabase database;

	[Persisted]
	private int sqlRetries;

	[Persisted]
	private bool revertToSelfAllowed;

	[ThreadStatic]
	private CultureInfo originalCulture;

	[ThreadStatic]
	private CultureInfo originalUICulture;

	protected override string DefaultEndpointName => "http";

	protected override string InstallPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\Bdc");

	protected override string VirtualPath => "BdcService.svc";

	public override string TypeName => Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_TypeName");

	public override Guid ApplicationClassId => new Guid("8801A560-B15B-41e5-A661-E1AC85BDAD9E");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public BdcServiceDatabase Database => database;

	public override SPAdministrationLink PropertiesLink => new SPAdministrationLink("/_admin/bdc/ManageBDCServiceApp.aspx?scenarioid=bdcservice&appid=" + base.Id.ToString());

	public override SPAdministrationLink ManageLink
	{
		get
		{
			BdcServiceApplicationProxy associatedProxy = GetAssociatedProxy();
			string text = ((associatedProxy != null) ? associatedProxy.Id.ToString() : string.Empty);
			return new SPAdministrationLink("/_admin/BDC/ViewBDCApplication.aspx?AppId=" + text);
		}
	}

	public int SqlConnectionRetries
	{
		get
		{
			return sqlRetries;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlConnectionRetriesNotNegative"));
			}
			sqlRetries = value;
			Update();
		}
	}

	public bool RevertToSelfAllowed
	{
		get
		{
			return revertToSelfAllowed;
		}
		set
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (!BdcAccessControlList.IsFarmAdministrator(SPFarm.LocalOrThrow, allowContentApplicationAccess: false))
			{
				throw new AccessDeniedException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_OnlyFarmAdminsAllowRevertToSelf"));
			}
			revertToSelfAllowed = value;
			Update();
		}
	}

	internal IEnumerable<SecurityIdentifier> WebFrontEndApplicationPools => GetDependentProcessIdentities();

	internal bool IsMigratedToContentDB => false;

	public BdcServiceApplication()
	{
	}

	private BdcServiceApplication(string name, BdcService service, SPIisWebServiceApplicationPool pool)
		: base(name, service, pool)
	{
		SPServiceApplicationUtilities.SetPartitionOptions(this, SPPartitionOptions.UniquePartitionPerSubscription);
		Status = SPObjectStatus.Disabled;
	}

	private BdcServiceApplication(string name, BdcService service, bool partitionMode, SPIisWebServiceApplicationPool pool)
		: base(name, service, pool)
	{
		SPServiceApplicationUtilities.SetPartitionOptions(this, partitionMode ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
		Status = SPObjectStatus.Disabled;
	}

	void IBdcServiceApplication.ReadSlicedXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid)
	{
		string[] tempErrors = null;
		MetadataObjectStruct tempStruct = readStruct;
		Execute("ReadSlicedXml", uint.MaxValue, delegate
		{
			try
			{
				ParseContext parseContext = new ParseContext();
				if (tempStruct.GetType().Equals(typeof(LobSystemStruct)))
				{
					using XmlReader xmlReader = CreateXmlReader(xml, sliced: true, packageContents);
					LobSystemStruct lobSystemStruct = tempStruct as LobSystemStruct;
					tempStruct = lobSystemStruct.Accessor.ReadXml(xmlReader, parseContext, packageContents, parentStruct, this, callerCultureLcid, GetDbSessionWrapper(parentStruct), sliced: true);
				}
				else
				{
					if (!tempStruct.GetType().Equals(typeof(ModelStruct)))
					{
						throw new ArgumentException("readStruct");
					}
					using XmlReader xmlReader2 = CreateXmlReader(xml, sliced: true, packageContents);
					ModelStruct modelStruct = tempStruct as ModelStruct;
					tempStruct = ((ModelAccessor)modelStruct.Accessor).ReadXml(xmlReader2, parseContext, packageContents, parentStruct, this, callerCultureLcid, GetDbSessionWrapper(parentStruct), sliced: true, updateModel: false);
				}
				tempErrors = parseContext.Errors;
				return (object)null;
			}
			catch (ArgumentException ex)
			{
				throw new PackageFormatException(ex.Message, ex);
			}
		});
		errors = tempErrors;
		readStruct = tempStruct;
	}

	string IBdcServiceApplication.WriteSlicedXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents)
	{
		return Execute("WriteSlicedXml", uint.MaxValue, () => WriteXml(metadataObjectStruct, packageContents, null, this, sliced: true));
	}

	internal static BdcServiceApplication Create(string name, BdcService service, SPDatabaseParameters databaseParameters, bool createServiceApplicationProxy, SPIisWebServiceApplicationPool applicationPool)
	{
		return Create(name, service, databaseParameters, createServiceApplicationProxy, applicationPool, partitionMode: false);
	}

	internal static BdcServiceApplication Create(string name, BdcService service, SPDatabaseParameters databaseParameters, bool createServiceApplicationProxy, SPIisWebServiceApplicationPool applicationPool, bool partitionMode)
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (null == service)
		{
			throw new ArgumentNullException("service");
		}
		if (databaseParameters == null)
		{
			throw new ArgumentNullException("databaseParameters");
		}
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		ULS.SendTraceTag(962999142u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplication::Create()");
		ULS.SendTraceTag(962999143u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Validating Database parameters");
		BdcServiceDatabase bdcServiceDatabase = ((SPGlobal.IsSPO && (string.IsNullOrEmpty(databaseParameters.Server) || databaseParameters.Server.Equals("WARNING_SPO_NO_SERVICE_DB_E6ECC41D-EB92-4AAF-8244-118AC73B542E") || string.IsNullOrEmpty(databaseParameters.Database) || databaseParameters.Database.Equals("WARNING_SPO_NO_SERVICE_DB_E6ECC41D-EB92-4AAF-8244-118AC73B542E"))) ? null : BdcServiceDatabase.Create(databaseParameters));
		ULS.SendTraceTag(962999144u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Creating the service app with application pool : {0}", applicationPool.DisplayName);
		BdcServiceApplication bdcServiceApplication = new BdcServiceApplication(name, service, partitionMode, applicationPool);
		bdcServiceApplication.database = bdcServiceDatabase;
		ULS.SendTraceTag(962999146u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Persisting the application '{0}' with Update.", bdcServiceApplication.Name);
		try
		{
			bdcServiceApplication.Update();
		}
		catch (SPDuplicateObjectException)
		{
			ULS.SendTraceTag(962999147u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "The service app already exists - trying to delete the newly created DB.");
			if (bdcServiceDatabase != null)
			{
				bdcServiceDatabase.Delete();
			}
			ULS.SendTraceTag(962999148u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "The service app already exists; deleted the newly created DB; now giving up.");
			throw;
		}
		BdcServiceApplicationProxy bdcServiceApplicationProxy = null;
		if (createServiceApplicationProxy)
		{
			ULS.SendTraceTag(962999149u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Creating the service app proxy for the newly created service app ");
			BdcServiceProxy value = SPFarm.Local.Services.GetValue<BdcServiceProxy>();
			if (value == null)
			{
				throw new BdcException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_ProxyNotInstalled"));
			}
			SPPartitionOptions partitionOptions = (partitionMode ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
			bdcServiceApplicationProxy = new BdcServiceApplicationProxy(name, value, bdcServiceApplication.Uri, partitionOptions);
			bdcServiceApplicationProxy.Update();
		}
		else
		{
			ULS.SendTraceTag(962999150u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Skipping creating the service app proxy for the newly created service app ");
		}
		if (createServiceApplicationProxy)
		{
			ULS.SendTraceTag(962999151u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Adding application proxy to default proxy group");
			SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
			sPServiceApplicationProxyGroup.Add(bdcServiceApplicationProxy);
			sPServiceApplicationProxyGroup.Update();
			ULS.SendTraceTag(962999152u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Application proxy added to default proxy group");
		}
		bdcServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "http");
		bdcServiceApplication.AddServiceEndpoint("https", SPIisWebServiceBindingType.Https, "https");
		ULS.SendTraceTag(962999153u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplication::Create()");
		return bdcServiceApplication;
	}

	internal void Update(string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance, SPIisWebServiceApplicationPool applicationPool)
	{
		if (applicationPool == null)
		{
			throw new ArgumentNullException("applicationPool");
		}
		try
		{
			ULS.SendTraceTag(962999156u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Updating BDC database to existing database.");
			SPDatabaseParameters databaseParameters = GetDatabaseParameters(dbServer, dbName, dbUserName, dbPassword, failOverServerInstance);
			if (database == null || !database.IsMatch(databaseParameters))
			{
				ULS.SendTraceTag(962999157u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Database parameters changed, will update the database.");
				BdcServiceDatabase bdcServiceDatabase = BdcServiceDatabase.Create(databaseParameters);
				ULS.SendTraceTag(962999158u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Persisting the newly created database object to config db.");
				try
				{
					bdcServiceDatabase.Update();
				}
				catch (SPDuplicateObjectException)
				{
					BdcService value = SPFarm.Local.Services.GetValue<BdcService>();
					SPServiceApplicationCollection applications = value.Applications;
					foreach (BdcServiceApplication item in applications)
					{
						if (!(item == null) && !(item.Id == base.Id))
						{
							if (item.Database.IsMatch(databaseParameters))
							{
								throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DatabaseAlreadyInUse"), new object[2] { dbName, dbServer }));
							}
							bdcServiceDatabase.Update(ensure: true);
						}
					}
				}
				ULS.SendTraceTag(962999159u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Setting BDC database to application.");
				BdcServiceDatabase bdcServiceDatabase2 = Database;
				bool flag = false;
				database = bdcServiceDatabase;
				try
				{
					Update();
					flag = true;
				}
				catch (Exception ex2)
				{
					database = bdcServiceDatabase2;
					ULS.SendTraceTag(1048611u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Updating BDC service application database to new database failed. Exception : {0}", ex2);
					throw;
				}
				if (flag && bdcServiceDatabase2 != null)
				{
					bdcServiceDatabase2.Delete();
				}
				ULS.SendTraceTag(962999160u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Updated the database.");
			}
			else
			{
				ULS.SendTraceTag(962999161u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "No update in database, just adding failOverServerInstance {0} to the existing database.", failOverServerInstance);
				database.AddFailoverServiceInstance(failOverServerInstance);
				database.Update();
				ULS.SendTraceTag(962999162u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "failOverServerInstance added to the existing database.");
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(962999344u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Updating BDC database to existing database failed. Exception : {0}", ex3);
			throw;
		}
		GrantContentDbAccess(applicationPool.GetSecurityIdentifier());
		ApplicationPool = applicationPool;
		Update();
	}

	private static SPDatabaseParameters GetDatabaseParameters(string dbServer, string dbName, string dbUserName, string dbPassword, string failOverServerInstance)
	{
		return SPDatabaseParameters.CreateParameters(dbName, dbServer, dbUserName, dbPassword, failOverServerInstance, SPDatabaseParameterOptions.None);
	}

	internal BdcServiceApplicationProxy GetAssociatedProxy()
	{
		BdcServiceApplicationProxy bdcServiceApplicationProxy = null;
		BdcServiceProxy value = SPFarm.Local.ServiceProxies.GetValue<BdcServiceProxy>();
		bdcServiceApplicationProxy = value.ApplicationProxies.GetValue<BdcServiceApplicationProxy>(Name);
		if (bdcServiceApplicationProxy == null || !IsConnected(bdcServiceApplicationProxy))
		{
			foreach (SPServiceApplicationProxy applicationProxy in value.ApplicationProxies)
			{
				if (IsConnected(applicationProxy))
				{
					bdcServiceApplicationProxy = applicationProxy as BdcServiceApplicationProxy;
					break;
				}
			}
		}
		return bdcServiceApplicationProxy;
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
		base.OnProcessIdentityChanged(processSecurityIdentifier);
		if (database != null)
		{
			database.GrantAccess(processSecurityIdentifier, "SPDataAccess");
			ULS.SendTraceTag(962999347u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Changed {0} to database owner.", processSecurityIdentifier.Translate(typeof(NTAccount)).ToString());
		}
		GrantContentDbAccess(processSecurityIdentifier);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(962999348u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplication::Provision()");
		RunWithConcurrencyRetries(delegate
		{
			Status = SPObjectStatus.Provisioning;
			Update();
		});
		try
		{
			if (database != null)
			{
				try
				{
					database.Provision();
				}
				catch (InvalidOperationException ex)
				{
					BdcServiceDatabase bdcServiceDatabase = database;
					database = null;
					Update();
					ULS.SendTraceTag(1718839092u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Database provision failed with the following error: {0}.", ex);
					try
					{
						bdcServiceDatabase.Delete();
					}
					catch (InvalidOperationException ex2)
					{
						ULS.SendTraceTag(1718839093u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting the database from config db failed: {0}.", ex2);
					}
					throw;
				}
				ULS.SendTraceTag(962999349u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Finished provisioning database.");
			}
			GrantContentDbAccess(ApplicationPool.GetSecurityIdentifier());
			base.Provision();
			ULS.SendTraceTag(962999350u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Finished superclass provisioning.");
		}
		catch
		{
			Status = SPObjectStatus.Offline;
			Update();
			throw;
		}
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(962999351u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplication::Provision()");
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(962999352u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceApplication::Unprovision()");
		Status = SPObjectStatus.Unprovisioning;
		Update();
		base.Unprovision(deleteData);
		if (deleteData)
		{
			if (database != null)
			{
				database.Unprovision();
			}
			DeleteExtensionData();
		}
		Status = SPObjectStatus.Disabled;
		Update();
		ULS.SendTraceTag(962999353u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceApplication::Unprovision()");
	}

	public override void Delete()
	{
		ULS.SendTraceTag(1630826618u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting BDC application named : {0}", Name);
		base.Delete();
		if (database != null)
		{
			ULS.SendTraceTag(1630826800u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting database for the application.");
			database.Delete();
			database = null;
		}
		DeleteExtensionData();
		ULS.SendTraceTag(1630826801u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Application deleted.");
	}

	private void RetrieveHeadersInfo()
	{
		if (OperationContext.Current != null && OperationContext.Current.IncomingMessageHeaders.FindHeader("IsTenantAdmin", "Bdc") != -1 && SPServiceApplicationUtilities.GetPartitionOptions(this) == SPPartitionOptions.UniquePartitionPerSubscription)
		{
			BdcAccessControlList.CameFromTenantAdminSite = OperationContext.Current.IncomingMessageHeaders.GetHeader<bool>("IsTenantAdmin", "Bdc");
		}
		else
		{
			BdcAccessControlList.CameFromTenantAdminSite = false;
		}
		if (OperationContext.Current != null && OperationContext.Current.IncomingMessageHeaders.FindHeader("CameThroughRemoteAdminService", "Bdc") != -1)
		{
			BdcAccessControlList.CameThroughRemoteAdminService = OperationContext.Current.IncomingMessageHeaders.GetHeader<bool>("CameThroughRemoteAdminService", "Bdc");
		}
		else
		{
			BdcAccessControlList.CameThroughRemoteAdminService = false;
		}
	}

	private T Execute<T>(string operationName, uint maxRunningTime, ExecuteDelegate<T> operation)
	{
		//IL_00a7: Expected O, but got Unknown
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Expected O, but got Unknown
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Expected O, but got Unknown
		try
		{
			object obj = null;
			RetrieveHeadersInfo();
			ULS.SendTraceTag(1714450795u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Entering Bdc '" + operationName + "' in BdcServiceApplication.");
			if (maxRunningTime == uint.MaxValue)
			{
				using (new SPMonitoredScope(operationName))
				{
					obj = operation();
				}
			}
			else
			{
				using (new SPMonitoredScope(operationName, maxRunningTime))
				{
					obj = operation();
				}
			}
			ULS.SendTraceTag(1714450796u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Completed Bdc '" + operationName + "' in BdcServiceApplication.");
			return (T)obj;
		}
		catch (BdcException ex)
		{
			BdcException ex2 = ex;
			ULS.SendTraceTag(962999395u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'" + Name + "' BdcServiceApplication logging server side " + ((Exception)(object)ex2).GetType().Name + " before marshalling and rethrowing on client side: " + ((object)ex2).ToString());
			ex2.ServerStackTrace = ((Exception)(object)ex2).StackTrace;
			throw new FaultException<BdcExceptionState>(ex2.State);
		}
		catch (MetadataException ex3)
		{
			ULS.SendTraceTag(962999396u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'" + Name + "' BdcServiceApplication logging server side " + ex3.GetType().Name + " before marshalling and rethrowing on client side: " + ex3.ToString());
			ex3.ServerStackTrace = ex3.StackTrace;
			throw new FaultException<MetadataExceptionState>(ex3.State);
		}
		catch (PackageFormatException ex4)
		{
			ULS.SendTraceTag(962999397u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'" + Name + "' BdcServiceApplication logging server side " + ex4.GetType().Name + " before marshalling and rethrowing on client side: " + ex4.ToString());
			ex4.ServerStackTrace = ex4.StackTrace;
			throw new FaultException<PackageFormatExceptionState>(ex4.State);
		}
		catch (ArgumentNullException ex5)
		{
			ULS.SendTraceTag(962999398u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "'" + Name + "' BdcServiceApplication logging server side " + ex5.GetType().Name + " before marshalling and rethrowing on client side: " + ex5.ToString());
			throw new FaultException<ArgumentNullException>(ex5);
		}
		catch (ArgumentOutOfRangeException ex6)
		{
			ULS.SendTraceTag(962999399u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'" + Name + "' BdcServiceApplication logging server side " + ex6.GetType().Name + " before marshalling and rethrowing on client side: " + ex6.ToString());
			throw new FaultException<ArgumentOutOfRangeException>(ex6);
		}
		catch (ArgumentException ex7)
		{
			ULS.SendTraceTag(962999400u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'" + Name + "' BdcServiceApplication logging server side " + ex7.GetType().Name + " before marshalling and rethrowing on client side: " + ex7.ToString());
			if (ex7.InnerException != null)
			{
				ex7 = new ArgumentException(ex7.Message, ex7.ParamName);
			}
			throw new FaultException<ArgumentException>(ex7);
		}
		catch (InvalidOperationException ex8)
		{
			ULS.SendTraceTag(962999401u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'" + Name + "' BdcServiceApplication logging server side " + ex8.GetType().Name + " before marshalling and rethrowing on client side: " + ex8.ToString());
			throw new FaultException<InvalidOperationException>(ex8);
		}
		catch (SqlException ex9)
		{
			ULS.SendTraceTag(962999402u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'" + Name + "' BdcServiceApplication logging server side " + ex9.GetType().Name + " before marshalling and rethrowing on client side: " + ex9.ToString());
			string text = string.Empty;
			SqlErrorCollection errors = ex9.Errors;
			if (errors.Count > 0)
			{
				text = errors[0].Number.ToString(CultureInfo.CurrentCulture);
			}
			BdcException ex10 = new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlException"), new object[1] { text }), (Exception)ex9);
			ex10.ServerStackTrace = ex9.StackTrace;
			throw new FaultException<BdcExceptionState>(ex10.State);
		}
		catch (Exception ex11)
		{
			ULS.SendTraceTag(962999403u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "'" + Name + "' BdcServiceApplication logging server side " + ex11.GetType().Name + " before marshalling and rethrowing on client side: " + ex11.ToString());
			BdcException ex12 = new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_UnknownException"), new object[1] { ex11.Message }), ex11);
			ex12.ServerStackTrace = ex11.StackTrace;
			ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceApplicationProxyUnexpectedException, null, Name, ex11.Message);
			throw new FaultException<BdcExceptionState>(ex12.State);
		}
		finally
		{
			BdcAccessControlList.CameFromTenantAdminSite = false;
			BdcAccessControlList.CameThroughRemoteAdminService = false;
		}
	}

	Guid[] IBdcServiceApplication.GetAllPartitionIds()
	{
		return Execute("GetAllPartitionIds", 1000u, () => GetPartitionIds(FetchingDataMode.All));
	}

	LocalizedNameStruct[] IBdcServiceApplication.GetAllLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
	{
		return Execute("GetAllLocalizedNames", 1000u, () => metadataObjectStruct.Accessor.GetAllLocalizedNames(metadataObjectStruct, settingId, merged, GetDbSessionWrapper(metadataObjectStruct)));
	}

	LocalizedNameStruct[] IBdcServiceApplication.GetAllLocalizedNames(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
	{
		return Execute("GetAllLocalizedNames", 1000u, () => MetadataObjectAccessor.GetAllLocalizedNames(metadataObjectId, partitionId, settingId, merged, GetDbSessionWrapper(partitionId)));
	}

	PropertyStruct[] IBdcServiceApplication.GetAllProperties(MetadataObjectStruct metadataObjectStruct, string settingId, bool merged)
	{
		return Execute("GetAllProperties", 1000u, delegate
		{
			DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(metadataObjectStruct);
			return metadataObjectStruct.Accessor.GetAllProperties(metadataObjectStruct, settingId, merged, dbSessionWrapper);
		});
	}

	PropertyStruct[] IBdcServiceApplication.GetAllProperties(uint metadataObjectId, Guid partitionId, string settingId, bool merged)
	{
		return Execute("GetAllProperties", 1000u, delegate
		{
			DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(partitionId);
			return MetadataObjectAccessor.GetAllProperties(metadataObjectId, partitionId, settingId, merged, dbSessionWrapper);
		});
	}

	void IBdcServiceApplication.SaveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string name, string settingId)
	{
		Execute("SaveLocalizedName", 1000u, delegate
		{
			metadataObjectStruct.Accessor.SaveLocalizedName(metadataObjectStruct, lcid, name, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.ClearLocalizedNames(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Execute("ClearLocalizedName", 1000u, delegate
		{
			metadataObjectStruct.Accessor.ClearLocalizedNames(metadataObjectStruct, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.RemoveLocalizedName(MetadataObjectStruct metadataObjectStruct, uint lcid, string settingId)
	{
		Execute("RemoveLocalizedName", 1000u, delegate
		{
			metadataObjectStruct.Accessor.RemoveLocalizedName(metadataObjectStruct, lcid, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.SaveProperty(MetadataObjectStruct metadataObjectStruct, PropertyStruct propertyStruct)
	{
		Execute("SaveProperty", 1000u, delegate
		{
			metadataObjectStruct.Accessor.SaveProperty(metadataObjectStruct, propertyStruct, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.ClearProperties(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		Execute("ClearProperties", 1000u, delegate
		{
			metadataObjectStruct.Accessor.ClearProperties(metadataObjectStruct, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.RemoveProperty(MetadataObjectStruct metadataObjectStruct, string name, string settingId)
	{
		Execute("RemoveProperty", 1000u, delegate
		{
			metadataObjectStruct.Accessor.RemoveProperty(metadataObjectStruct, name, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	bool IBdcServiceApplication.HaveRights(MetadataObjectStruct metadataObjectStruct, BdcRights rights, bool fallBack, string settingId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AccessControlledMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		return Execute("HaveRights", 1000u, () => accessor.HaveRights(metadataObjectStruct, rights, settingId, fallBack, GetDbSessionWrapper(metadataObjectStruct)));
	}

	AccessControlEntryStruct[] IBdcServiceApplication.GetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback)
	{
		AccessControlledMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
		return Execute("GetAccessControlEntries", 1000u, () => accessor.GetAccessControlEntriesExternal(metadataObjectStruct, settingId, fallback, GetDbSessionWrapper(metadataObjectStruct)));
	}

	void IBdcServiceApplication.SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId)
	{
		BcsUsage usageEvent = new BcsUsage("SetBcsPermission", "", "", "", "", 0, "", "");
		SPSimpleUsageEventLog.WriteLog(usageEvent);
		IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
		Execute("SetAccessControlEntries", 1000u, delegate
		{
			accessor.SetAccessControlEntries(metadataObjectStruct, aces, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	MetadataObjectStruct IBdcServiceApplication.Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct)
	{
		return Execute("Create", 1000u, () => rawValues.Accessor.Create(rawValues, parentStruct, GetDbSessionWrapper(rawValues)));
	}

	MetadataObjectStruct IBdcServiceApplication.Update(MetadataObjectStruct metadataObjectStruct)
	{
		return Execute("Update", 1000u, () => metadataObjectStruct.Accessor.Update(metadataObjectStruct, GetDbSessionWrapper(metadataObjectStruct)));
	}

	void IBdcServiceApplication.Delete(MetadataObjectStruct metadataObjectStruct)
	{
		if (metadataObjectStruct is ModelStruct)
		{
			BcsUsage usageEvent = new BcsUsage("DeleteBDCModel", "", "", "", "", 0, "", "");
			SPSimpleUsageEventLog.WriteLog(usageEvent);
		}
		Execute("Delete", uint.MaxValue, delegate
		{
			metadataObjectStruct.Accessor.Delete(metadataObjectStruct, GetDbSessionWrapper(metadataObjectStruct));
			if (metadataObjectStruct is AdministrationMetadataCatalogStruct && IsMigratedToContentDB)
			{
				Guid guid = Guid.Empty;
				try
				{
					guid = metadataObjectStruct.PartitionId;
					List<SPContentDatabase> serviceDataDsn = DbObjectFactory.GetServiceDataDsn(guid);
					if (serviceDataDsn != null && serviceDataDsn.Count > 0 && serviceDataDsn[0] != null)
					{
						ULS.SendTraceTag(8783123u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Resetting service data DSN ({0}) for partition {1}", serviceDataDsn[0].Name, guid.ToString());
						SPServiceDataMap.ResetServiceDataDsn(guid, ServiceExtensionType.BDC, serviceDataDsn[0]);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8783124u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Resetting service data DSN for partition {0} failed. Exception is: {1}", guid.ToString(), ex);
				}
			}
			return (object)null;
		});
	}

	void IBdcServiceApplication.MergeXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct mergedStruct, string settingId, int callerCultureLcid)
	{
		string[] tempErrors = null;
		MetadataObjectStruct tempStruct = mergedStruct;
		Execute("MergeXml", uint.MaxValue, delegate
		{
			try
			{
				using (XmlReader xmlReader = CreateXmlReader(xml, sliced: false, packageContents))
				{
					ParseContext parseContext = new ParseContext();
					tempStruct = tempStruct.Accessor.MergeXml(xmlReader, parseContext, packageContents, parentStruct, settingId, this, callerCultureLcid, GetDbSessionWrapper(parentStruct));
					tempErrors = parseContext.Errors;
				}
				return (object)null;
			}
			catch (ArgumentException ex)
			{
				throw new PackageFormatException(ex.Message, ex);
			}
		});
		errors = tempErrors;
		mergedStruct = tempStruct;
	}

	void IBdcServiceApplication.ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct parentStruct, ref MetadataObjectStruct readStruct, int callerCultureLcid)
	{
		string[] tempErrors = null;
		MetadataObjectStruct tempStruct = readStruct;
		Execute("ReadXml", uint.MaxValue, delegate
		{
			try
			{
				using XmlReader xmlReader = CreateXmlReader(xml, sliced: false, packageContents);
				ParseContext parseContext = new ParseContext();
				tempStruct = tempStruct.Accessor.ReadXml(xmlReader, parseContext, packageContents, parentStruct, this, callerCultureLcid, GetDbSessionWrapper(parentStruct), sliced: false);
				tempErrors = parseContext.Errors;
				return (object)null;
			}
			catch (ArgumentException ex)
			{
				throw new PackageFormatException(ex.Message, ex);
			}
		});
		errors = tempErrors;
		readStruct = tempStruct;
	}

	string IBdcServiceApplication.WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId)
	{
		return Execute("WriteXml", uint.MaxValue, () => WriteXml(metadataObjectStruct, packageContents, settingId, this, sliced: false));
	}

	void IBdcServiceApplication.CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct)
	{
		IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
		Execute("CopyAclAcrossChildren", uint.MaxValue, delegate
		{
			accessor.CopyAclAcrossChildren(metadataObjectStruct, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
		Execute("CopyAclAcrossChildren", uint.MaxValue, delegate
		{
			accessor.CopyAclAcrossChildrenForSetting(metadataObjectStruct, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId)
	{
		IndividuallySecurableMetadataObjectAccessor accessor = metadataObjectStruct.Accessor as IndividuallySecurableMetadataObjectAccessor;
		Execute("CopyAclToSetting", 1000u, delegate
		{
			accessor.CopyAclToSetting(metadataObjectStruct, settingId, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	Guid IBdcServiceApplication.GetServiceApplicationId()
	{
		return Execute("GetServiceApplicationId", 1000u, () => base.Id);
	}

	CacheInvalidationRecordStruct[] IBdcServiceApplication.GetCacheInvalidationRecordsSince(DateTime dateTime)
	{
		return Execute("GetCacheInvalidationRecordsSince", 1000u, () => ApplicationRegistryAccessor.Value.GetCacheInvalidationRecordsSince(dateTime, GetCachingDatabaseSessionWrapper()));
	}

	ModelStruct IBdcServiceApplication.ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel)
	{
		return ((IBdcServiceApplication)this).ImportPackage(xml, out errors, packageContents, adminStruct, settingId, callerCultureLcid, updateModel, Guid.NewGuid());
	}

	ModelStruct IBdcServiceApplication.ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct adminStruct, string settingId, int callerCultureLcid, bool updateModel, Guid jobId)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		SwitchCulture(callerCultureLcid);
		try
		{
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(callerCultureLcid);
			string[] tempErrors = null;
			DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(adminStruct);
			ModelStruct modelStruct = Execute("ImportPackage", uint.MaxValue, () => ApplicationRegistryAccessor.Value.ImportPackage(xml, out tempErrors, packageContents, adminStruct, settingId, this, callerCultureLcid, dbSessionWrapper, sliced: false, updateModel, jobId));
			errors = tempErrors;
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				LobSystemStruct[] lobSystemsReferencedByEntitiesAssociatedWithModel = LobSystemAccessor.Value.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelStruct.Id, LobSystemConstants.LobSystemsInModelQuery.OwnedLobSystemsInModel, adminStruct.PartitionId, dbSessionWrapper);
				LobSystemStruct[] array = lobSystemsReferencedByEntitiesAssociatedWithModel;
				foreach (LobSystemStruct lobSystemStruct in array)
				{
					BcsUsage usageEvent = new BcsUsage("ImportBDCModel", ((object)lobSystemStruct.SystemType).ToString(), "", lobSystemStruct.Id.ToString(NumberFormatInfo.InvariantInfo), "", 0, "", "");
					SPSimpleUsageEventLog.WriteLog(usageEvent);
				}
			}
			return modelStruct;
		}
		finally
		{
			RevertCulture();
		}
	}

	double IBdcServiceApplication.GetImportProgress(Guid jobId, Guid partitionId)
	{
		return Execute("GetImportProgress", 1000u, () => ApplicationRegistryAccessor.Value.GetImportProgress(jobId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	string IBdcServiceApplication.ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId)
	{
		BcsUsage usageEvent = new BcsUsage("ExportBDCModel", "", "", "", "", 0, "", "");
		SPSimpleUsageEventLog.WriteLog(usageEvent);
		return Execute("ExportPackage", uint.MaxValue, () => ApplicationRegistryAccessor.Value.ExportPackage(modelStruct, packageContents, settingId, this, GetDbSessionWrapper(modelStruct), sliced: false));
	}

	ModelStruct IBdcServiceApplication.GetModelById(uint modelId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetModelById", 1000u, () => (ModelStruct)ModelAccessor.Value.GetMetadataObjectById(modelId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	ModelStruct[] IBdcServiceApplication.GetModelsByName(string wildcardedName, int callerCultureLcid, Guid partitionId)
	{
		return Execute("GetModelsByName", 10000u, () => ModelAccessor.Value.GetModelsByName(wildcardedName, callerCultureLcid, partitionId, GetDbSessionWrapper(partitionId)));
	}

	ModelStruct IBdcServiceApplication.GetModelByName(string name, Guid partitionId)
	{
		return Execute("GetModelByName", 1000u, () => ModelAccessor.Value.GetModelByName(name, partitionId, GetDbSessionWrapper(partitionId)));
	}

	ModelStruct[] IBdcServiceApplication.GetModelsByEntityId(uint entityId, Guid partitionId)
	{
		return Execute("GetModelsByEntityId", 1000u, () => ModelAccessor.Value.GetModelsByEntityId(entityId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	void IBdcServiceApplication.AddEntityToModel(ModelStruct modelStruct, EntityStruct entityStruct)
	{
		Execute("AddEntityToModel", 1000u, delegate
		{
			ModelAccessor.Value.AddEntityToModel(modelStruct, entityStruct, GetDbSessionWrapper(modelStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.RemoveEntityFromModel(ModelStruct modelStruct, EntityStruct entityStruct)
	{
		Execute("RemoveEntityFromModel", 1000u, delegate
		{
			ModelAccessor.Value.RemoveEntityFromModel(modelStruct, entityStruct, GetDbSessionWrapper(modelStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.DeleteNoCascade(MetadataObjectStruct metadataObjectStruct)
	{
		Execute("DeleteNoCascade", 1000u, delegate
		{
			if (metadataObjectStruct is ModelStruct modelStruct)
			{
				ModelAccessor.Value.DeleteNoCascade(modelStruct, GetDbSessionWrapper(metadataObjectStruct));
				return (object)null;
			}
			if (metadataObjectStruct is EntityStruct entityStruct)
			{
				EntityAccessor.Value.DeleteNoCascade(entityStruct, GetDbSessionWrapper(metadataObjectStruct));
				return (object)null;
			}
			metadataObjectStruct.Accessor.Delete(metadataObjectStruct, GetDbSessionWrapper(metadataObjectStruct));
			return (object)null;
		});
	}

	ModelStruct IBdcServiceApplication.ReadXml(string xml, out string[] errors, PackageContents packageContents, MetadataObjectStruct applicationRegistryStruct, int callerCultureLcid, bool updateModel)
	{
		string[] tempErrors = null;
		MetadataObjectStruct tempApplicationRegistryStruct = applicationRegistryStruct;
		ModelStruct result = Execute("ReadXml", uint.MaxValue, delegate
		{
			try
			{
				using XmlReader xmlReader = CreateXmlReader(xml, sliced: false, packageContents);
				ParseContext parseContext = new ParseContext();
				ModelStruct result2 = ModelAccessor.Value.ReadXml(xmlReader, parseContext, packageContents, tempApplicationRegistryStruct, this, callerCultureLcid, GetDbSessionWrapper(applicationRegistryStruct), sliced: false, updateModel);
				tempErrors = parseContext.Errors;
				return result2;
			}
			catch (ArgumentException ex)
			{
				throw new PackageFormatException(ex.Message, ex);
			}
		});
		errors = tempErrors;
		return result;
	}

	List<byte[]> IBdcServiceApplication.GetLobSystemAllAssembliesBytes(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetLobSystemAllAssembliesBytes", 20000u, () => LobSystemAccessor.Value.GetLobSystemAllAssembliesBytes(lobSystemStruct, GetDbSessionWrapper(lobSystemStruct)));
	}

	byte[] IBdcServiceApplication.GetLobSystemProxyAssemblyBytesByLobSystemId(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetLobSystemProxyAssemblyBytesByLobSystemId", 20000u, () => LobSystemAccessor.Value.GetLobSystemProxyAssemblyBytesByLobSystemId(lobSystemStruct, GetDbSessionWrapper(lobSystemStruct)));
	}

	ProxyGenerationResult IBdcServiceApplication.GetLobSystemDataByLobSystem(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetLobSystemDataByLobSystem", 20000u, () => LobSystemAccessor.Value.GetLobSystemDataByLobSystem(lobSystemStruct, GetDbSessionWrapper(lobSystemStruct)));
	}

	void IBdcServiceApplication.SetLobSystemDataByLobSystemId(uint lobSystemId, ProxyGenerationResult proxyGenerationResult, Guid partitionId)
	{
		Execute("SetLobSystemDataByLobSystemId", 20000u, delegate
		{
			LobSystemAccessor.Value.SetLobSystemDataByLobSystemId(lobSystemId, proxyGenerationResult, partitionId, GetDbSessionWrapper(partitionId));
			return (object)null;
		});
	}

	LobSystemStruct IBdcServiceApplication.GetLobSystemByName(string name, Guid partitionId)
	{
		return Execute("GetLobSystemByName", 1000u, () => LobSystemAccessor.Value.GetLobSystemByName(name, partitionId, GetDbSessionWrapper(partitionId)));
	}

	LobSystemStruct[] IBdcServiceApplication.GetLobSystemsLikeName(string searchLikeName, int callerCultureLcid, Guid partitionId)
	{
		return Execute("GetLobSystemsLikeName", 10000u, delegate
		{
			DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(partitionId);
			return LobSystemAccessor.Value.GetLobSystemsLikeName(searchLikeName, callerCultureLcid, partitionId, dbSessionWrapper);
		});
	}

	LobSystemStruct[] IBdcServiceApplication.GetLobSystemsReferencedByEntitiesAssociatedWithModel(uint modelId, LobSystemConstants.LobSystemsInModelQuery queryMode, Guid partitionId)
	{
		return Execute("GetLobSystemsReferencedByEntitiesAssociatedWithModel", 1000u, delegate
		{
			DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(partitionId);
			return LobSystemAccessor.Value.GetLobSystemsReferencedByEntitiesAssociatedWithModel(modelId, queryMode, partitionId, dbSessionWrapper);
		});
	}

	LobSystemStruct IBdcServiceApplication.GetLobSystemById(uint lobSystemId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetLobSystemById", 1000u, delegate
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(partitionId);
			LobSystemStruct lobSystemStruct = (LobSystemStruct)LobSystemAccessor.Value.GetMetadataObjectById(lobSystemId, performErrorCheck, partitionId, dbSessionWrapper);
			if (BdcAccessControlList.CameThroughRemoteAdminService && (lobSystemStruct == null || !LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper).AccessCheck((BdcRights)2)))
			{
				ULS.SendTraceTag(1718838069u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Do not have permission to read {0} with name {1} and Id {2}", new object[3]
				{
					"LobSystem",
					(lobSystemStruct == null) ? "<not found>" : lobSystemStruct.Name,
					lobSystemId
				}));
				throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
			}
			return lobSystemStruct;
		});
	}

	int IBdcServiceApplication.GetEntityCount(uint lobSystemId, Guid partitionId)
	{
		return Execute("GetEntityCount", 1000u, () => LobSystemAccessor.Value.GetEntityCount(lobSystemId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	string IBdcServiceApplication.GetSystemUtilityTypeNameForLobSystem(LobSystemStruct lobSystemStruct)
	{
		return Execute("GetSystemUtilityTypeNameForLobSystem", 1000u, () => LobSystemAccessor.Value.GetSystemUtilityTypeNameForLobSystem(lobSystemStruct, GetDbSessionWrapper(lobSystemStruct)));
	}

	void IBdcServiceApplication.GenerateProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
	{
		Execute("GenerateProxyAssemblyForLobSystem", uint.MaxValue, delegate
		{
			LobSystemAccessor.Value.GenerateProxyAssemblyForLobSystem(lobSystemStruct, this, GetDbSessionWrapper(lobSystemStruct));
			return (object)null;
		});
	}

	void IBdcServiceApplication.DeleteProxyAssemblyForLobSystem(LobSystemStruct lobSystemStruct)
	{
		Execute("DeleteProxyAssemblyForLobSystem", 1000u, delegate
		{
			LobSystemAccessor.Value.DeleteProxyAssemblyForLobSystem(lobSystemStruct, this, GetDbSessionWrapper(lobSystemStruct));
			return (object)null;
		});
	}

	LobSystemInstanceStruct[] IBdcServiceApplication.GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId)
	{
		return Execute("GetLobSystemInstancesForLobSystem", 1000u, () => LobSystemInstanceAccessor.Value.GetLobSystemInstancesForLobSystem(lobSystemId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	LobSystemInstanceStruct IBdcServiceApplication.GetLobSystemInstanceById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetLobSystemInstanceById", 1000u, delegate
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(partitionId);
			LobSystemInstanceStruct lobSystemInstanceStruct = (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.GetMetadataObjectById(lobSystemInstanceId, performErrorCheck, partitionId, dbSessionWrapper);
			if (BdcAccessControlList.CameThroughRemoteAdminService && (lobSystemInstanceStruct == null || !LobSystemInstanceAccessor.Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper).AccessCheck((BdcRights)2)))
			{
				ULS.SendTraceTag(1718838070u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Do not have permission to read {0} with name {1} and Id {2}", new object[3]
				{
					"LobSystemInstance",
					(lobSystemInstanceStruct == null) ? "<not found>" : lobSystemInstanceStruct.Name,
					lobSystemInstanceId
				}));
				throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
			}
			return lobSystemInstanceStruct;
		});
	}

	DataClassStruct[] IBdcServiceApplication.GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
	{
		return Execute("GetDataClassesForSystem", 1000u, () => DataClassAccessor.Value.GetDataClassesForSystem(lobSystemId, activeOnly, partitionId, GetDbSessionWrapper(partitionId)));
	}

	DataClassStruct IBdcServiceApplication.GetDataClassById(uint dataClassId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetDataClassById", 1000u, () => (DataClassStruct)DataClassAccessor.Value.GetMetadataObjectById(dataClassId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	EntityStruct[] IBdcServiceApplication.GetEntitiesReferencedByModelId(uint metadataObjectId, EntityConstants.EntitiesInModelQuery mode, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesReferencedByModelId", 1000u, () => EntityAccessor.Value.GetEntitiesReferencedByModelId(metadataObjectId, mode, activeOnly, partitionId, GetDbSessionWrapper(partitionId)));
	}

	EntityStruct[] IBdcServiceApplication.GetEntitiesLikeNameAndNamespace(string wildcardedNamespace, string wildcardedName, int callerCultureLcid, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesLikeNameAndNamespace", 20000u, () => EntityAccessor.Value.GetEntitiesLikeNameAndNamespace(wildcardedNamespace, wildcardedName, callerCultureLcid, activeOnly, partitionId, GetDbSessionWrapper(partitionId)));
	}

	EntityStruct IBdcServiceApplication.GetEntityWithNameAndNamespace(string @namespace, string name, Guid partitionId)
	{
		return Execute("GetEntityWithNameAndNamespace", 1000u, () => EntityAccessor.Value.GetEntityWithNameAndNamespace(@namespace, name, partitionId, GetDbSessionWrapper(partitionId)));
	}

	EntityStruct IBdcServiceApplication.GetEntityWithNameAndNamespaceAndVersion(string @namespace, string name, Version version, Guid partitionId)
	{
		return Execute("GetEntityWithNameAndNamespaceAndVersion", 1000u, () => EntityAccessor.Value.GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, partitionId, GetDbSessionWrapper(partitionId)));
	}

	EntityStruct[] IBdcServiceApplication.GetEntitiesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesForSystem", 1000u, () => EntityAccessor.Value.GetEntitiesForSystem(lobSystemId, activeOnly, partitionId, GetDbSessionWrapper(partitionId)));
	}

	EntityStruct[] IBdcServiceApplication.GetEntitiesForAssociationAndRole(uint associationId, byte role, bool activeOnly, Guid partitionId)
	{
		return Execute("GetEntitiesForAssociationAndRole", 1000u, () => EntityAccessor.Value.GetEntitiesForAssociationAndRole(associationId, role, activeOnly, partitionId, GetDbSessionWrapper(partitionId)));
	}

	void IBdcServiceApplication.GetEntityNameAndNamespacesForAssociationAndRole(uint associationId, byte role, out string[] namespaces, out string[] names, Guid partitionId)
	{
		string[] innerNamespaces = null;
		string[] innerNames = null;
		Execute("GetEntityNameAndNamespacesForAssociationAndRole", 1000u, delegate
		{
			EntityAccessor.Value.GetEntityNameAndNamespacesForAssociationAndRole(associationId, role, out innerNamespaces, out innerNames, partitionId, GetDbSessionWrapper(partitionId));
			return (object)null;
		});
		namespaces = innerNamespaces;
		names = innerNames;
	}

	void IBdcServiceApplication.SetDefaultActionForEntity(EntityStruct entityStruct, string actionName, Guid partitionId)
	{
		Execute("SetDefaultActionForEntity", 1000u, delegate
		{
			EntityAccessor.Value.SetDefaultActionForEntity(entityStruct, actionName, partitionId, GetDbSessionWrapper(partitionId));
			return (object)null;
		});
	}

	EntityStruct IBdcServiceApplication.GetEntityById(uint entityId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetEntityById", 1000u, () => (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(entityId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	EntityStruct IBdcServiceApplication.Create(EntityStruct rawValues, LobSystemStruct lobSystemStruct, ModelStruct modelStruct)
	{
		return Execute("Create", 1000u, () => EntityAccessor.Value.Create(rawValues, lobSystemStruct, modelStruct, GetDbSessionWrapper(rawValues)));
	}

	EntityStruct IBdcServiceApplication.Activate(EntityStruct rawValues)
	{
		return Execute("Activate", 15000u, () => EntityAccessor.Value.Activate(rawValues, GetDbSessionWrapper(rawValues)));
	}

	EntityStruct IBdcServiceApplication.Deactivate(EntityStruct rawValues)
	{
		return Execute("Deactivate", 10000u, () => EntityAccessor.Value.Deactivate(rawValues, GetDbSessionWrapper(rawValues)));
	}

	ActivationErrorRecordStruct[] IBdcServiceApplication.BulkSwitchActiveOrValidate(ref EntityStruct[] rawValues, bool validate, ModelStruct modelStruct)
	{
		EntityStruct[] refRawValues = rawValues;
		ActivationErrorRecordStruct[] result = Execute("BulkSwitchActiveOrValidate", 60000u, delegate
		{
			Guid partitionId = Guid.Empty;
			if (modelStruct != null)
			{
				partitionId = modelStruct.PartitionId;
			}
			else if (refRawValues != null && refRawValues.Length > 0)
			{
				partitionId = refRawValues[0].PartitionId;
			}
			return EntityAccessor.Value.BulkSwitchActiveOrValidate(ref refRawValues, validate, modelStruct, GetDbSessionWrapper(partitionId));
		});
		rawValues = refRawValues;
		return result;
	}

	ActionStruct IBdcServiceApplication.GetActionById(uint actionId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetActionById", 1000u, () => (ActionStruct)ActionAccessor.Value.GetMetadataObjectById(actionId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	ActionStruct[] IBdcServiceApplication.GetActionsForEntity(uint entityId, Guid partitionId)
	{
		return Execute("GetActionsForEntity", 1000u, () => ActionAccessor.Value.GetActionsForEntity(entityId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	ActionParameterStruct IBdcServiceApplication.GetActionParameterById(uint actionParameterId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetActionParameterById", 1000u, () => (ActionParameterStruct)ActionParameterAccessor.Value.GetMetadataObjectById(actionParameterId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	ActionParameterStruct[] IBdcServiceApplication.GetActionParametersForAction(uint actionId, Guid partitionId)
	{
		return Execute("GetActionParametersForAction", 1000u, () => ActionParameterAccessor.Value.GetActionParametersForAction(actionId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	IdentifierStruct IBdcServiceApplication.GetIdentifierById(uint identifierId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetIdentifierById", 1000u, () => (IdentifierStruct)IdentifierAccessor.Value.GetMetadataObjectById(identifierId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	IdentifierStruct[] IBdcServiceApplication.GetIdentifiersForEntity(uint entityId, Guid partitionId)
	{
		return Execute("GetIdentifiersForEntity", 1000u, () => IdentifierAccessor.Value.GetIdentifiersForEntity(entityId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	MethodStruct IBdcServiceApplication.GetMethodById(uint methodId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetMethodById", 1000u, () => (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(methodId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	MethodStruct[] IBdcServiceApplication.GetMethodsForDataClass(uint dataClassId, Guid partitionId)
	{
		return Execute("GetMethodsForDataClass", 1000u, () => MethodAccessor.Value.GetMethodsForDataClass(dataClassId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	bool IBdcServiceApplication.IsMethodInstantiated(uint methodId, Guid partitionId)
	{
		return Execute("IsMethodInstantiated", 1000u, () => MethodAccessor.Value.IsInstantiated(methodId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	FilterDescriptorStruct IBdcServiceApplication.GetFilterDescriptorById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetFilterDescriptorById", 1000u, () => (FilterDescriptorStruct)FilterDescriptorAccessor.Value.GetMetadataObjectById(filterDescriptorId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	FilterDescriptorStruct[] IBdcServiceApplication.GetFilterDescriptorsForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetFilterDescriptorsForMethod", 1000u, () => FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	MethodInstanceStruct IBdcServiceApplication.GetMethodInstanceById(uint methodInstanceId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetMethodInstanceById", 1000u, () => (MethodInstanceStruct)MethodInstanceAccessor.Value.GetMetadataObjectById(methodInstanceId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	MethodInstanceStruct[] IBdcServiceApplication.GetMethodInstancesForDataClass(uint dataClassId, Guid partitionId)
	{
		return Execute("GetMethodInstancesForDataClass", 1000u, () => MethodInstanceAccessor.Value.GetMethodInstancesForDataClass(dataClassId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	MethodInstanceStruct[] IBdcServiceApplication.GetMethodInstancesForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetMethodInstancesForMethod", 1000u, () => MethodInstanceAccessor.Value.GetMethodInstancesForMethod(methodId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	bool IBdcServiceApplication.CheckPathInMethodInstances(uint dataClassId, string dottedPath, MethodInstanceType type, Guid partitionId, out uint methodInstanceId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		uint mid = 0u;
		bool result = Execute("CheckPathInMethodInstances", 1000u, delegate
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			uint methodInstanceId2;
			bool result2 = MethodInstanceAccessor.Value.CheckPathInMethodInstances(dataClassId, dottedPath, partitionId, type, out methodInstanceId2, GetDbSessionWrapper(partitionId));
			mid = methodInstanceId2;
			return result2;
		});
		methodInstanceId = mid;
		return result;
	}

	ParameterStruct IBdcServiceApplication.GetParameterById(uint parameterId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetParameterById", 1000u, () => (ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(parameterId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	ParameterStruct[] IBdcServiceApplication.GetParametersForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetParametersForMethod", 1000u, () => ParameterAccessor.Value.GetParametersForMethod(methodId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	bool IBdcServiceApplication.IsParameterReferencedByMethodInstance(uint parameterId, Guid partitionId)
	{
		return Execute("IsParameterReferencedByMethodInstance", 1000u, () => ParameterAccessor.Value.IsParameterReferencedByMethodInstance(parameterId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	string IBdcServiceApplication.GetTypeReflectorTypeNameForParameter(ParameterStruct parameterStruct)
	{
		return Execute("GetTypeReflectorTypeNameForParameter", 1000u, () => ParameterAccessor.Value.GetTypeReflectorTypeNameForParameter(parameterStruct, GetDbSessionWrapper(parameterStruct)));
	}

	TypeDescriptorStruct[] IBdcServiceApplication.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
	{
		return Execute("GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor", 1000u, () => TypeDescriptorAccessor.Value.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor(typeDescriptorStruct, GetDbSessionWrapper(typeDescriptorStruct)));
	}

	TypeDescriptorStruct[] IBdcServiceApplication.GetFieldTypeDescriptorsByMethodInstance(string methodInstanceName, EntityStruct entityStruct)
	{
		return Execute("GetFieldTypeDescriptorsByMethodInstance", 1000u, () => TypeDescriptorAccessor.Value.GetFieldTypeDescriptorsByMethodInstance(methodInstanceName, entityStruct, GetDbSessionWrapper(entityStruct)));
	}

	TypeDescriptorStruct IBdcServiceApplication.GetTypeDescriptorById(uint typeDescriptorId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetTypeDescriptorById", 1000u, () => (TypeDescriptorStruct)TypeDescriptorAccessor.Value.GetMetadataObjectById(typeDescriptorId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	TypeDescriptorStruct IBdcServiceApplication.GetRootTypeDescriptorForParameter(uint parameterId, Guid partitionId)
	{
		return Execute("GetRootTypeDescriptorForParameter", 1000u, () => TypeDescriptorAccessor.Value.GetRootTypeDescriptorForParameter(parameterId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	TypeDescriptorStruct[] IBdcServiceApplication.GetTypeDescriptorsByNameAndLevelForParameter(string name, uint parameterId, int level, Guid partitionId)
	{
		return Execute("GetTypeDescriptorsByNameAndLevelForParameter", 1000u, () => TypeDescriptorAccessor.Value.GetTypeDescriptorsByNameAndLevelForParameter(parameterId, name, level, partitionId, GetDbSessionWrapper(partitionId)));
	}

	TypeDescriptorStruct[] IBdcServiceApplication.GetChildTypeDescriptorsForTypeDescriptor(uint parentTypeDescriptorId, Guid partitionId)
	{
		return Execute("GetChildTypeDescriptorsForTypeDescriptor", 1000u, () => TypeDescriptorAccessor.Value.GetChildTypeDescriptorsForTypeDescriptor(parentTypeDescriptorId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	TypeDescriptorStruct[] IBdcServiceApplication.GetTypeDescriptorsForFilterDescriptor(uint filterDescriptorId, Guid partitionId)
	{
		return Execute("GetTypeDescriptorsForFilterDescriptor", 1000u, () => TypeDescriptorAccessor.Value.GetTypeDescriptorsForFilterDescriptor(filterDescriptorId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	DefaultValueStruct[] IBdcServiceApplication.GetDefaultValuesForTypeDescriptor(uint typeDescriptorId, Guid partitionId)
	{
		return Execute("GetDefaultValuesForTypeDescriptor", 1000u, () => TypeDescriptorAccessor.Value.GetDefaultValuesForTypeDescriptor(typeDescriptorId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	void IBdcServiceApplication.SetDefaultValuesForTypeDescriptor(DefaultValueStruct defaultValueStruct, Guid partitionId)
	{
		Execute("SetDefaultValuesForTypeDescriptor", 1000u, delegate
		{
			TypeDescriptorAccessor.Value.SetDefaultValuesForTypeDescriptor(defaultValueStruct, partitionId, GetDbSessionWrapper(partitionId));
			return (object)null;
		});
	}

	void IBdcServiceApplication.DeleteDefaultValueForTypeDescriptor(uint typeDescriptorId, uint methodInstanceId, Guid partitionId)
	{
		Execute("DeleteDefaultValueForTypeDescriptor", 1000u, delegate
		{
			TypeDescriptorAccessor.Value.DeleteDefaultValueForTypeDescriptor(typeDescriptorId, methodInstanceId, partitionId, GetDbSessionWrapper(partitionId));
			return (object)null;
		});
	}

	uint IBdcServiceApplication.GetLevelForTypeDescriptor(TypeDescriptorStruct typeDescriptorStruct)
	{
		return Execute("GetLevelForTypeDescriptor", 1000u, () => TypeDescriptorAccessor.Value.GetLevelForTypeDescriptor(typeDescriptorStruct, GetDbSessionWrapper(typeDescriptorStruct)));
	}

	TypeDescriptorStruct IBdcServiceApplication.Create(TypeDescriptorStruct rawValues, TypeDescriptorStruct parentTypeDescriptorStruct, ParameterStruct parameterStruct)
	{
		return Execute("Create", 1000u, () => TypeDescriptorAccessor.Value.Create(rawValues, parentTypeDescriptorStruct, parameterStruct, this, GetDbSessionWrapper(rawValues)));
	}

	TypeDescriptorStruct IBdcServiceApplication.MergeXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, string settingId, int callerCultureLcid)
	{
		string[] tempErrors = null;
		TypeDescriptorStruct result = Execute("MergeXml", uint.MaxValue, delegate
		{
			try
			{
				MetadataObjectStruct metadataObjectStruct = ((parameterStruct == null) ? ((MetadataObjectStruct)parentTypeDescriptorStruct) : ((MetadataObjectStruct)parameterStruct));
				using XmlReader xmlReader = CreateXmlReader(xml, sliced: false, packageContents);
				ParseContext parseContext = new ParseContext();
				TypeDescriptorStruct result2 = TypeDescriptorAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, parameterStruct, parentTypeDescriptorStruct, settingId, this, callerCultureLcid, GetDbSessionWrapper(metadataObjectStruct));
				tempErrors = parseContext.Errors;
				return result2;
			}
			catch (ArgumentException ex)
			{
				throw new PackageFormatException(ex.Message, ex);
			}
		});
		errors = tempErrors;
		return result;
	}

	TypeDescriptorStruct IBdcServiceApplication.ReadXml(string xml, out string[] errors, PackageContents packageContents, ParameterStruct parameterStruct, TypeDescriptorStruct parentTypeDescriptorStruct, int callerCultureLcid)
	{
		string[] tempErrors = null;
		TypeDescriptorStruct result = Execute("ReadXml", uint.MaxValue, delegate
		{
			try
			{
				MetadataObjectStruct metadataObjectStruct = ((parameterStruct == null) ? ((MetadataObjectStruct)parentTypeDescriptorStruct) : ((MetadataObjectStruct)parameterStruct));
				using XmlReader xmlReader = CreateXmlReader(xml, sliced: false, packageContents);
				ParseContext parseContext = new ParseContext();
				TypeDescriptorStruct result2 = TypeDescriptorAccessor.Value.ReadXml(xmlReader, parseContext, packageContents, parameterStruct, parentTypeDescriptorStruct, this, callerCultureLcid, GetDbSessionWrapper(metadataObjectStruct), sliced: false);
				tempErrors = parseContext.Errors;
				return result2;
			}
			catch (ArgumentException ex)
			{
				throw new PackageFormatException(ex.Message, ex);
			}
		});
		errors = tempErrors;
		return result;
	}

	AssociationStruct IBdcServiceApplication.GetAssociationById(uint associationId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetAssociationById", 1000u, () => (AssociationStruct)AssociationAccessor.Value.GetMetadataObjectById(associationId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationStruct[] IBdcServiceApplication.GetAssociationsForEntityAndRole(uint entityId, byte role, bool activeOnly, Guid partitionId)
	{
		return Execute("GetAssociationsForEntityAndRole", 1000u, () => AssociationAccessor.Value.GetAssociationsForEntityAndRole(entityId, role, activeOnly, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationStruct[] IBdcServiceApplication.GetAssociationsForDataClass(uint dataClassId, Guid partitionId)
	{
		return Execute("GetAssociationsForDataClass", 1000u, () => AssociationAccessor.Value.GetAssociationsForDataClass(dataClassId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationStruct[] IBdcServiceApplication.GetAssociationsForMethod(uint methodId, Guid partitionId)
	{
		return Execute("GetAssociationsForMethod", 1000u, () => AssociationAccessor.Value.GetAssociationsForMethod(methodId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationMemberStruct[] IBdcServiceApplication.GetAssociationMembersInRole(uint associationId, byte role, Guid partitionId)
	{
		return Execute("GetAssociationMembersInRole", 1000u, () => AssociationAccessor.Value.GetAssociationMembersInRole(associationId, role, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationGroupStruct IBdcServiceApplication.GetAssociationGroupById(uint associationGroupId, bool performErrorCheck, Guid partitionId)
	{
		return Execute("GetAssociationGroupById", 1000u, () => (AssociationGroupStruct)AssociationGroupAccessor.Value.GetMetadataObjectById(associationGroupId, performErrorCheck, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationGroupStruct[] IBdcServiceApplication.GetAssociationGroupsForEntity(uint entityId, Guid partitionId)
	{
		return Execute("GetAssociationGroupsForEntity", 1000u, () => AssociationGroupAccessor.Value.GetAssociationGroupsForEntity(entityId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationReferenceStruct[] IBdcServiceApplication.GetAssociationReferencesForAssociationGroup(uint associationGroupId, Guid partitionId)
	{
		return Execute("GetAssociationReferencesForAssociationGroup", 1000u, () => AssociationGroupAccessor.Value.GetAssociationReferencesForAssociationGroup(associationGroupId, partitionId, GetDbSessionWrapper(partitionId)));
	}

	AssociationGroupStruct IBdcServiceApplication.AddAssociationReferenceToAssociationGroup(AssociationGroupStruct associationGroupStruct, ref AssociationReferenceStruct associationReferenceStruct)
	{
		AssociationReferenceStruct tmpRefStruct = associationReferenceStruct;
		associationGroupStruct = Execute("AddAssociationReferenceToAssociationGroup", 1000u, () => AssociationGroupAccessor.Value.AddAssociationReferenceToAssociationGroup(associationGroupStruct, ref tmpRefStruct, GetDbSessionWrapper(associationGroupStruct)));
		associationReferenceStruct = tmpRefStruct;
		return associationGroupStruct;
	}

	void IBdcServiceApplication.DeleteAssociationReferenceFromAssociationGroup(AssociationReferenceStruct associationReferenceStruct, Guid partitionId)
	{
		Execute("DeleteAssociationReferenceFromAssociationGroup", 1000u, delegate
		{
			AssociationGroupAccessor.Value.DeleteAssociationReferenceFromAssociationGroup(associationReferenceStruct, partitionId, GetDbSessionWrapper(partitionId));
			return (object)null;
		});
	}

	SafetyNetStruct[] IBdcServiceApplication.GetThrottlingRules()
	{
		return Execute("GetThrottlingRules", 1000u, delegate
		{
			SafetyNetStruct[] safetyNetStructs = SafetyNetAccessor.Value.GetSafetyNetStructs(GetCachingDatabaseSessionWrapper());
			if (safetyNetStructs != null && safetyNetStructs.Length > 0)
			{
				return safetyNetStructs;
			}
			foreach (SPContentDatabase item in DbObjectFactory.GetAllServiceDataDsn())
			{
				try
				{
					safetyNetStructs = SafetyNetAccessor.Value.GetSafetyNetStructs(new DbSessionWrapper(item.SqlSession, SqlConnectionRetries, this, "bcs"));
					if (safetyNetStructs != null && safetyNetStructs.Length > 0)
					{
						return safetyNetStructs;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5805761u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot get throttings from database {0}. Exception is:\n{1}", item.Name, ex.Message);
				}
			}
			return (SafetyNetStruct[])null;
		});
	}

	void IBdcServiceApplication.AddThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		Execute("AddThrottlingRule", 1000u, delegate
		{
			SafetyNetAccessor.Value.SetSafetyNetStruct(safetyNetStruct, GetCachingDatabaseSessionWrapper());
			foreach (SPContentDatabase allExtensionEnabledDatabase in DbObjectFactory.GetAllExtensionEnabledDatabases())
			{
				try
				{
					SafetyNetAccessor.Value.SetSafetyNetStruct(safetyNetStruct, new DbSessionWrapper(allExtensionEnabledDatabase.SqlSession, SqlConnectionRetries, this, "bcs"));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5779807u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot update database {0}. Exception is:\n{1}", allExtensionEnabledDatabase.Name, ex.Message);
				}
			}
			return (object)null;
		});
	}

	void IBdcServiceApplication.RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		Execute("RemoveThrottlingRule", 1000u, delegate
		{
			SafetyNetAccessor.Value.RemoveSafetyNetStruct(safetyNetStruct, GetCachingDatabaseSessionWrapper());
			foreach (SPContentDatabase allExtensionEnabledDatabase in DbObjectFactory.GetAllExtensionEnabledDatabases())
			{
				try
				{
					SafetyNetAccessor.Value.RemoveSafetyNetStruct(safetyNetStruct, new DbSessionWrapper(allExtensionEnabledDatabase.SqlSession, SqlConnectionRetries, this, "bcs"));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5779808u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot update database {0}. Exception is:\n{1}", allExtensionEnabledDatabase.Name, ex.Message);
				}
			}
			return (object)null;
		});
	}

	public string GetXmlSchemaForView(MethodInstanceStruct methodInstanceStruct)
	{
		throw new InvalidProgramException();
	}

	private string WriteXml(MetadataObjectStruct metadataObjectStruct, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, bool sliced)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		DbSessionWrapper dbSessionWrapper = GetDbSessionWrapper(metadataObjectStruct);
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			switch (MetadataObjectAccessor.GetVerifiedType(metadataObjectStruct.Id, dbSessionWrapper))
			{
			case MetadataObjectConstants.MetadataObjectType.LobSystem:
			{
				LobSystemStruct lobSystemStruct = metadataObjectStruct as LobSystemStruct;
				IAccessControlList accessControlList3 = LobSystemAccessor.Value.GetAccessControlList(lobSystemStruct, dbSessionWrapper);
				if (!accessControlList3.AccessCheck((BdcRights)2))
				{
					ULS.SendTraceTag(1718838072u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[2] { "LobSystem", lobSystemStruct.Name }));
					ULS.SendTraceTag(1731226232u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList3, (MemberInfo)metadataObjectStruct.GetType(), metadataObjectStruct.Name));
					throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
				}
				break;
			}
			case MetadataObjectConstants.MetadataObjectType.LobSystemInstance:
			{
				LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
				IAccessControlList accessControlList2 = LobSystemInstanceAccessor.Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper);
				if (!accessControlList2.AccessCheck((BdcRights)2))
				{
					ULS.SendTraceTag(1718838073u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[2] { "LobSystemInstance", lobSystemInstanceStruct.Name }));
					ULS.SendTraceTag(1731226233u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList2, (MemberInfo)metadataObjectStruct.GetType(), metadataObjectStruct.Name));
					throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
				}
				break;
			}
			default:
				if ((packageContents & PackageContents.Permissions) != PackageContents.None)
				{
					AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = metadataObjectStruct.Accessor as AccessControlledMetadataObjectAccessor;
					IAccessControlList accessControlList = accessControlledMetadataObjectAccessor.GetAccessControlList(metadataObjectStruct, dbSessionWrapper);
					if (!accessControlList.AccessCheck((BdcRights)2))
					{
						ULS.SendTraceTag(1731226234u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.CurrentCulture, "Do not have permission to read {0} with name {1}", new object[2] { "IMetadataObject", metadataObjectStruct.Name }));
						ULS.SendTraceTag(1731226416u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, (MemberInfo)metadataObjectStruct.GetType(), metadataObjectStruct.Name));
						throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_DoNotHavePermissionToRead")));
					}
				}
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = CreateXmlWriter(stringBuilder))
		{
			metadataObjectStruct.Accessor.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		}
		return stringBuilder.ToString();
	}

	private XmlReader CreateXmlReader(string xml, bool sliced, PackageContents contents)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		string text = null;
		text = SPUtility.GetVersionedGenericSetupPath("Template\\xml", 15);
		if (sliced)
		{
			XmlReader reader = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Model\" type =\"bdc:Model\"/>\r\n  <xs:complexType name=\"Model\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"LobSystems\" type=\"bdc:LobSystems\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystems\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystem\" type=\"bdc:LobSystem\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"MetadataObject\" abstract=\"true\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayNames\" type=\"bdc:LocalizedDisplayNames\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"LocalizedDisplayNameLCIDKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@LCID\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"Properties\" type=\"bdc:Properties\" minOccurs=\"0\" maxOccurs=\"1\">\r\n        <xs:unique name=\"PropertyNameKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Slice\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"DefaultDisplayName\" type=\"bdc:NameString\"/>\r\n    <xs:attribute name=\"IsCached\" type=\"xs:boolean\" default=\"true\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"IndividuallySecurableMetadataObject\" abstract=\"true\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AccessControlList\" type=\"bdc:AccessControlList\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayNames\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LocalizedDisplayName\" type=\"bdc:LocalizedDisplayName\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LocalizedDisplayName\" mixed=\"true\">\r\n    <xs:attribute name=\"LCID\" type=\"xs:integer\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystem\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Proxy\" type=\"xs:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name=\"LobSystemInstances\" type=\"bdc:LobSystemInstances\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"LobSystemInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Entities\" type=\"bdc:Entities\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"EntityNameNamespaceVersionKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n              <xs:field xpath=\"@Namespace\"/>\r\n              <xs:field xpath=\"@Version\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Type\" type=\"bdc:LobSystemType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"LobSystemType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Database\"/>\r\n      <xs:enumeration value=\"DotNetAssembly\"/>\r\n      <xs:enumeration value=\"Wcf\"/>\r\n      <xs:enumeration value=\"WebService\"/>\r\n      <xs:enumeration value=\"Custom\"/>\r\n      <xs:enumeration value=\"OData\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"LobSystemInstances\">\r\n    <xs:sequence>\r\n      <xs:element name=\"LobSystemInstance\" type=\"bdc:LobSystemInstance\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"LobSystemInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\"/>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Entities\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Entity\" type=\"bdc:Entity\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"MethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"Entity\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Identifiers\" type=\"bdc:Identifiers\" minOccurs=\"0\">\r\n            <xs:unique name=\"IdentifierNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Methods\" type=\"bdc:Methods\" minOccurs=\"0\">\r\n            <xs:unique name=\"MethodNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"AssociationGroups\" type=\"bdc:AssociationGroups\" minOccurs=\"0\">\r\n            <xs:unique name=\"AssociationGroupNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Actions\" type=\"bdc:Actions\" minOccurs=\"0\">\r\n            <xs:unique name=\"ActionNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n        <xs:attribute name=\"Version\" type=\"bdc:VersionString\" use=\"required\"/>\r\n        <xs:attribute name=\"EstimatedInstanceCount\" type=\"bdc:InstanceCount\" default=\"10000\"/>\r\n        <xs:attribute name=\"DefaultOperationMode\" type=\"bdc:OperationModeType\" default=\"Default\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"OperationModeType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Online\"/>\r\n      <xs:enumeration value=\"Cached\"/>\r\n      <xs:enumeration value=\"Offline\"/>\r\n      <xs:enumeration value=\"Default\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"AssociationGroups\">\r\n    <xs:sequence>\r\n      <xs:element name =\"AssociationGroup\" type=\"bdc:AssociationGroup\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:unique name=\"AssociationReferenceAssociationNameEntityNameEntityNamespaceKey\">\r\n          <xs:selector xpath=\"*\"/>\r\n          <xs:field xpath=\"@EntityNamespace\"/>\r\n          <xs:field xpath=\"@EntityName\"/>\r\n          <xs:field xpath=\"@AssociationName\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name =\"AssociationGroup\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"AssociationReference\" type=\"bdc:AssociationReference\" minOccurs=\"1\" maxOccurs=\"unbounded\" />\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"AssociationReference\">\r\n    <xs:attribute name=\"EntityNamespace\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"EntityName\" type=\"bdc:NameString\" use=\"optional\" />\r\n    <xs:attribute name=\"AssociationName\" type=\"bdc:NameString\" use=\"required\" />\r\n    <xs:attribute name=\"Reverse\" type=\"xs:boolean\" use=\"optional\" default=\"false\" />\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifiers\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Identifier\" type=\"bdc:Identifier\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Identifier\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:IdentifierType\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"IdentifierType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"System.Boolean\"/>\r\n      <xs:enumeration value=\"System.Byte\"/>\r\n      <xs:enumeration value=\"System.Char\"/>\r\n      <xs:enumeration value=\"System.DateTime\"/>\r\n      <xs:enumeration value=\"System.Decimal\"/>\r\n      <xs:enumeration value=\"System.Double\"/>\r\n      <xs:enumeration value=\"System.Guid\"/>\r\n      <xs:enumeration value=\"System.Int16\"/>\r\n      <xs:enumeration value=\"System.Int32\"/>\r\n      <xs:enumeration value=\"System.Int64\"/>\r\n      <xs:enumeration value=\"System.SByte\"/>\r\n      <xs:enumeration value=\"System.Single\"/>\r\n      <xs:enumeration value=\"System.String\"/>\r\n      <xs:enumeration value=\"System.TimeSpan\"/>\r\n      <xs:enumeration value=\"System.UInt16\"/>\r\n      <xs:enumeration value=\"System.UInt32\"/>\r\n      <xs:enumeration value=\"System.UInt64\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Methods\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Method\" type=\"bdc:Method\" minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n        <xs:key name=\"ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:Parameter\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"ParameterNameRef\" refer=\"bdc:ParameterNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@ReturnParameterName\"/>\r\n        </xs:keyref>\r\n        <xs:key name=\"MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:MethodInstances/*\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n        </xs:key>\r\n        <xs:keyref name=\"DefaultValueMethodInstanceNameRef\" refer=\"bdc:MethodMethodInstanceNameKey\">\r\n          <xs:selector xpath=\".//bdc:DefaultValue\"/>\r\n          <xs:field xpath=\"@MethodInstanceName\"/>\r\n        </xs:keyref>\r\n      </xs:element>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Method\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"FilterDescriptors\" type=\"bdc:FilterDescriptors\" minOccurs=\"0\" maxOccurs=\"1\">\r\n            <xs:unique name=\"FilterDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"Parameters\" type=\"bdc:Parameters\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n          <xs:element name =\"MethodInstances\" type=\"bdc:MethodInstances\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"IsStatic\" type=\"xs:boolean\" default=\"true\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptors\">\r\n    <xs:sequence>\r\n      <xs:element name=\"FilterDescriptor\" type=\"bdc:FilterDescriptor\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"FilterDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:FilterDescriptorType\" use=\"required\"/>\r\n        <xs:attribute name=\"FilterField\" type=\"bdc:NameString\" use=\"optional\" />\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"FilterDescriptorType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Limit\"/>\r\n      <xs:enumeration value=\"PageNumber\"/>\r\n      <xs:enumeration value=\"Wildcard\"/>\r\n      <xs:enumeration value=\"UserContext\"/>\r\n      <xs:enumeration value=\"UserCulture\"/>\r\n      <xs:enumeration value=\"Username\"/>\r\n      <xs:enumeration value=\"Password\"/>\r\n      <xs:enumeration value=\"LastId\"/>\r\n      <xs:enumeration value=\"SsoTicket\"/>\r\n      <xs:enumeration value=\"UserProfile\"/>\r\n      <xs:enumeration value=\"Comparison\"/>\r\n      <xs:enumeration value=\"Timestamp\"/>\r\n      <xs:enumeration value=\"Input\"/>\r\n      <xs:enumeration value=\"Output\"/>\r\n      <xs:enumeration value=\"InputOutput\"/>\r\n      <xs:enumeration value=\"Batching\"/>\r\n      <xs:enumeration value=\"BatchingTermination\"/>\r\n      <xs:enumeration value=\"ActivityId\"/>\r\n      <xs:enumeration value=\"Sorting\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n\r\n  <xs:complexType name=\"MethodInstances\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"Association\" type=\"bdc:Association\">\r\n        <xs:unique name=\"SourceEntityNameNamespaceKey\">\r\n          <xs:selector xpath=\"bdc:SourceEntity\"/>\r\n          <xs:field xpath=\"@Name\"/>\r\n          <xs:field xpath=\"@Namespace\"/>\r\n        </xs:unique>\r\n      </xs:element>\r\n      <xs:element name=\"MethodInstance\" type=\"bdc:MethodInstance\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"MethodInstance\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:IndividuallySecurableMetadataObject\">\r\n        <xs:attribute name=\"Type\" type=\"bdc:MethodInstanceType\" use=\"required\"/>\r\n        <xs:attribute name=\"Default\" type=\"xs:boolean\" use=\"optional\" default=\"false\"/>\r\n        <xs:attribute name=\"ReturnParameterName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorLevel\" type=\"bdc:ReturnTypeDescriptorLevel\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReturnTypeDescriptorPath\" type=\"xs:string\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"MethodInstanceType\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"Finder\"/>\r\n      <xs:enumeration value=\"SpecificFinder\"/>\r\n      <xs:enumeration value=\"GenericInvoker\"/>\r\n      <xs:enumeration value=\"IdEnumerator\"/>\r\n      <xs:enumeration value=\"ChangedIdEnumerator\"/>\r\n      <xs:enumeration value=\"DeletedIdEnumerator\"/>\r\n      <xs:enumeration value=\"Scalar\"/>\r\n      <xs:enumeration value=\"AccessChecker\"/>\r\n      <xs:enumeration value=\"AssociationNavigator\" />\r\n      <xs:enumeration value=\"Associator\" />\r\n      <xs:enumeration value=\"Disassociator\" />\r\n      <xs:enumeration value=\"Creator\"/>\r\n      <xs:enumeration value=\"Deleter\"/>\r\n      <xs:enumeration value=\"Updater\"/>\r\n      <xs:enumeration value=\"StreamAccessor\"/>\r\n      <xs:enumeration value=\"BinarySecurityDescriptorAccessor\"/>\r\n      <xs:enumeration value=\"BulkSpecificFinder\"/>\r\n      <xs:enumeration value=\"BulkAssociatedIdEnumerator\" />\r\n      <xs:enumeration value=\"BulkAssociationNavigator\" />\r\n      <xs:enumeration value=\"BulkIdEnumerator\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"Parameters\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Parameter\" type=\"bdc:Parameter\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Parameter\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"TypeDescriptor\" type=\"bdc:TypeDescriptor\"/>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Direction\" type=\"bdc:ParameterDirection\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"ParameterDirection\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"In\"/>\r\n      <xs:enumeration value=\"Out\"/>\r\n      <xs:enumeration value=\"InOut\"/>\r\n      <xs:enumeration value=\"Return\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"TypeDescriptor\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"Interpretation\" type=\"bdc:Interpretation\" minOccurs=\"0\"/>\r\n          <xs:element name=\"DefaultValues\" type=\"bdc:DefaultValues\" minOccurs=\"0\">\r\n            <xs:unique name=\"DefaultValueMethodInstanceNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@MethodInstanceName\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n          <xs:element name=\"TypeDescriptors\" type=\"bdc:TypeDescriptors\" minOccurs=\"0\">\r\n            <xs:unique name=\"TypeDescriptorNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"TypeName\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n        <xs:attribute name=\"LobName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IdentifierName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityName\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"ForeignIdentifierAssociationEntityNamespace\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"AssociatedFilter\" type=\"bdc:NameString\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsCollection\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"ReadOnly\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"CreatorField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"UpdaterField\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"PreUpdaterField\" type =\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n        <xs:attribute name=\"Significant\" type=\"xs:boolean\" default=\"true\" use=\"optional\"/>\r\n        <xs:attribute name=\"IsSortInput\" type=\"xs:boolean\" default=\"false\" use=\"optional\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValues\">\r\n    <xs:sequence>\r\n      <xs:element name=\"DefaultValue\" type=\"bdc:DefaultValue\" minOccurs=\"1\" maxOccurs=\"unbounded\" nillable=\"true\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DefaultValue\" mixed=\"true\">\r\n    <xs:attribute name=\"MethodInstanceName\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Type\" type=\"bdc:TypeDescriptorTypeNameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Interpretation\">\r\n    <xs:choice minOccurs=\"1\" maxOccurs=\"unbounded\">\r\n      <xs:element name=\"ConvertType\" type=\"bdc:ConvertType\" />\r\n      <xs:element name=\"NormalizeDateTime\" type=\"bdc:NormalizeDateTime\" />\r\n      <xs:element name=\"NormalizeString\" type=\"bdc:NormalizeString\" />\r\n    </xs:choice>\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"ConvertType\">\r\n    <xs:attribute name=\"LOBType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"BDCType\" type=\"bdc:TypeNameString\" use=\"required\" />\r\n    <xs:attribute name=\"LOBLocale\" type=\"bdc:TypeNameString\" use=\"optional\" />\r\n  </xs:complexType>\r\n\r\n  <xs:simpleType name=\"StringNormalizeMode\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"NoChange\" />\r\n      <xs:enumeration value=\"NormalizeToEmptyString\" />\r\n      <xs:enumeration value=\"NormalizeToNull\" />\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  \r\n  <xs:complexType name=\"NormalizeString\">\r\n    <xs:attribute name=\"FromLOB\" type=\"bdc:StringNormalizeMode\" use=\"required\" />\r\n    <xs:attribute name=\"ToLOB\" type=\"bdc:StringNormalizeMode\" use=\"required\" />\r\n  </xs:complexType>\r\n\r\n\r\n  <xs:simpleType name=\"LobDateTimeMode\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"UTC\" />\r\n      <xs:enumeration value=\"Local\" />\r\n      <xs:enumeration value=\"Unspecified\" />\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n\r\n  <xs:complexType name=\"NormalizeDateTime\">\r\n    <xs:attribute name=\"LobDateTimeMode\" type=\"bdc:LobDateTimeMode\" use=\"required\" />\r\n  </xs:complexType>\r\n\r\n  <xs:complexType name=\"TypeDescriptors\">\r\n    <xs:sequence>\r\n      <xs:element name=\"TypeDescriptor\" type=\"bdc:TypeDescriptor\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Actions\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Action\" type=\"bdc:Action\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Action\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:sequence>\r\n          <xs:element name=\"ActionParameters\" type=\"bdc:ActionParameters\" minOccurs=\"0\">\r\n            <xs:unique name=\"ActionParameterNameKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Name\"/>\r\n            </xs:unique>\r\n            <xs:unique name=\"ActionParameterIndexKey\">\r\n              <xs:selector xpath=\"*\"/>\r\n              <xs:field xpath=\"@Index\"/>\r\n            </xs:unique>\r\n          </xs:element>\r\n        </xs:sequence>\r\n        <xs:attribute name=\"Position\" type=\"bdc:ActionPosition\" use=\"required\"/>\r\n        <xs:attribute name=\"IsOpenedInNewWindow\" type=\"xs:boolean\" default=\"false\"/>\r\n        <xs:attribute name=\"Url\" type=\"bdc:UrlString\" use=\"required\"/>\r\n        <xs:attribute name=\"ImageUrl\" type=\"bdc:UrlString\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"ActionParameters\">\r\n    <xs:sequence>\r\n      <xs:element name=\"ActionParameter\" type=\"bdc:ActionParameter\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"ActionParameter\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MetadataObject\">\r\n        <xs:attribute name=\"Index\" type=\"bdc:Ordinal\" use=\"required\"/>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Association\">\r\n    <xs:complexContent>\r\n      <xs:extension base=\"bdc:MethodInstance\">\r\n        <xs:sequence>\r\n          <xs:element name=\"SourceEntity\" type=\"bdc:SourceEntity\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n          <xs:element name=\"DestinationEntity\" type=\"bdc:DestinationEntity\" minOccurs=\"1\" maxOccurs=\"1\"/>\r\n        </xs:sequence>\r\n      </xs:extension>\r\n    </xs:complexContent>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"SourceEntity\">\r\n    <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"DestinationEntity\">\r\n    <xs:attribute name=\"Namespace\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Property\" mixed=\"true\">\r\n    <xs:attribute name=\"Name\" type=\"bdc:NameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Type\" type=\"bdc:TypeNameString\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Properties\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Property\" type=\"bdc:Property\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"Ordinal\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"0\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"InstanceCount\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"0\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"ReturnTypeDescriptorLevel\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"0\"/>\r\n      <xs:maxInclusive value=\"29\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"ActionPosition\">\r\n    <xs:restriction base=\"xs:integer\">\r\n      <xs:minInclusive value=\"1\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:complexType name=\"AccessControlList\">\r\n    <xs:sequence>\r\n      <xs:element name=\"AccessControlEntry\" type=\"bdc:AccessControlEntry\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"AccessControlEntry\">\r\n    <xs:sequence>\r\n      <xs:element name=\"Right\" type=\"bdc:Right\" minOccurs=\"1\" maxOccurs=\"unbounded\"/>\r\n    </xs:sequence>\r\n    <xs:attribute name=\"Principal\" type=\"xs:string\" use=\"required\"/>\r\n    <xs:attribute name=\"Slice\" type=\"xs:string\" use=\"optional\"/>\r\n  </xs:complexType>\r\n  <xs:complexType name=\"Right\">\r\n    <xs:attribute name=\"BdcRight\" type=\"bdc:BdcRightName\" use=\"required\"/>\r\n  </xs:complexType>\r\n  <xs:simpleType name=\"BdcRightName\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"None\"/>\r\n      <xs:enumeration value=\"Execute\"/>\r\n      <xs:enumeration value=\"Edit\"/>\r\n      <xs:enumeration value=\"SetPermissions\"/>\r\n      <xs:enumeration value=\"SelectableInClients\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"NameString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"255\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"TypeDescriptorTypeNameString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"255\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"TypeNameString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"255\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"UrlString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:minLength value=\"1\"/>\r\n      <xs:maxLength value=\"2080\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n  <xs:simpleType name=\"VersionString\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:pattern value=\"[0-9]+(\\.[0-9]+){1,3}\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n</xs:schema>\r\n"));
			XmlSchema schema = XmlSchema.Read(reader, null);
			xmlReaderSettings.Schemas.Add(schema);
			XmlReader reader2 = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n</xs:schema>"));
			XmlSchema schema2 = XmlSchema.Read(reader2, null);
			xmlReaderSettings.Schemas.Add(schema2);
		}
		else if ((contents & PackageContents.Model) == PackageContents.Model)
		{
			xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog", Path.Combine(text, "BDCMetadata.xsd"));
			XmlReader reader3 = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>"));
			XmlSchema schema3 = XmlSchema.Read(reader3, null);
			xmlReaderSettings.Schemas.Add(schema3);
		}
		else
		{
			xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources", Path.Combine(text, "BDCMetadataResource.xsd"));
			XmlReader reader4 = XmlReader.Create(new StringReader("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"\r\n           xmlns:bdc=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           targetNamespace=\"http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources\"\r\n           elementFormDefault=\"qualified\">\r\n  <xs:element name=\"Action\" type =\"bdc:Action\"/>\r\n  <xs:element name=\"ActionParameter\" type =\"bdc:ActionParameter\"/>\r\n  <xs:element name=\"Association\" type =\"bdc:Association\"/>\r\n  <xs:element name=\"AssociationGroup\" type =\"bdc:AssociationGroup\"/>\r\n  <xs:element name=\"Entity\" type =\"bdc:Entity\"/>\r\n  <xs:element name=\"FilterDescriptor\" type =\"bdc:FilterDescriptor\"/>\r\n  <xs:element name=\"Identifier\" type =\"bdc:Identifier\"/>\r\n  <xs:element name=\"LobSystem\" type =\"bdc:LobSystem\"/>\r\n  <xs:element name=\"LobSystemInstance\" type =\"bdc:LobSystemInstance\"/>\r\n  <xs:element name=\"Method\" type =\"bdc:Method\"/>\r\n  <xs:element name=\"MethodInstance\" type =\"bdc:MethodInstance\"/>\r\n  <xs:element name=\"Parameter\" type =\"bdc:Parameter\"/>\r\n  <xs:element name=\"TypeDescriptor\" type =\"bdc:TypeDescriptor\"/>\r\n</xs:schema>"));
			XmlSchema schema4 = XmlSchema.Read(reader4, null);
			xmlReaderSettings.Schemas.Add(schema4);
		}
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		XmlParserContext inputContext = new XmlParserContext(null, null, "", XmlSpace.None);
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		return XmlReader.Create(new StringReader(xml), xmlReaderSettings, inputContext);
	}

	private XmlWriter CreateXmlWriter(StringBuilder buffer)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = Encoding.Unicode;
		xmlWriterSettings.Indent = true;
		return XmlWriter.Create(new StringWriter(buffer, CultureInfo.InvariantCulture), xmlWriterSettings);
	}

	private Guid[] GetAllPartitionIdsInternal(DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999404u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetAllPartitionIds");
		IDbCommand command = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAllPartitionIds", dbSessionWrapper);
		IList<Guid> list = new List<Guid>();
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(command))
		{
			while (dataReader.Read())
			{
				list.Add((Guid)dataReader["PartitionId"]);
			}
		}
		Guid[] array = new Guid[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	private void SwitchCulture(int lcid)
	{
		CultureInfo cultureInfo = new CultureInfo(lcid);
		originalCulture = Thread.CurrentThread.CurrentCulture;
		originalUICulture = Thread.CurrentThread.CurrentUICulture;
		Thread.CurrentThread.CurrentCulture = cultureInfo;
		Thread.CurrentThread.CurrentUICulture = cultureInfo;
	}

	private void RevertCulture()
	{
		Thread.CurrentThread.CurrentCulture = originalCulture;
		Thread.CurrentThread.CurrentUICulture = originalUICulture;
	}

	protected override void OnDependentProcessIdentityChanged()
	{
		base.OnDependentProcessIdentityChanged();
		BdcAccessControlList.ClearWebFrontEndApplicationPools();
	}

	private DbSessionWrapper GetDbSessionWrapper(MetadataObjectStruct metadataObjectStruct)
	{
		if (metadataObjectStruct == null)
		{
			ULS.SendTraceTag(5829080u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Got null metadata object struct. Won't be able to get service data DSN.");
		}
		Guid partitionId = metadataObjectStruct?.PartitionId ?? Guid.Empty;
		return GetDbSessionWrapper(partitionId, SqlConnectionRetries);
	}

	private DbSessionWrapper GetDbSessionWrapper(Guid partitionId)
	{
		return GetDbSessionWrapper(partitionId, SqlConnectionRetries);
	}

	private DbSessionWrapper GetDbSessionWrapper(Guid partitionId, int retries)
	{
		if (SPGlobal.IsSPO)
		{
			if (partitionId == Guid.Empty)
			{
				return GetCachingDatabaseSessionWrapper();
			}
			List<SPContentDatabase> dbs = DbObjectFactory.GetServiceDataDsn(partitionId);
			if (dbs != null && dbs.Count > 0 && dbs[0] != null)
			{
				ULS.SendTraceTag(5570974u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Using Content DB ({0}) for partition {1}", dbs[0].Name, partitionId.ToString());
			}
			else
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					try
					{
						dbs = SPServiceDataMap.GetServiceDataDsn(partitionId, ServiceExtensionType.BDC, ServiceExtensionOption.CreateNew);
						if (dbs != null && dbs.Count > 0 && dbs[0] != null)
						{
							ULS.SendTraceTag(6911118u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "To set Service Data DSN on Content DB ({0}) for partition {1}", dbs[0].Name, partitionId.ToString());
							SPServiceDataMap.SetServiceDataDsn(partitionId, ServiceExtensionType.BDC, dbs[0]);
							BdcDatabaseExtension.EnsureRolePermissionsOnContentDatabase(dbs[0]);
							BdcService.GrantApplicationPoolAccess(dbs[0]);
						}
						else
						{
							ULS.SendTraceTag(6911119u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "MinDB is enabled and database has been migrated, but we cannot get Content database for partitionId {0}. ", partitionId);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6911117u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Creating and setting new Service Data DSN for partition {0} got Exception: {1}", partitionId.ToString(), ex);
					}
				});
			}
			if (dbs != null && dbs.Count > 0 && dbs[0] != null)
			{
				return new DbSessionWrapper(dbs[0].SqlSession, retries, this, "bcs");
			}
			ULS.SendTraceTag(5570976u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Cannot get any DB for partition {0}", partitionId.ToString());
			return null;
		}
		ULS.SendTraceTag(5570975u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Using service database for partition {0}", partitionId.ToString());
		return GetServiceDatabaseSessionWrapper(partitionId, retries);
	}

	internal DbSessionWrapper GetServiceDatabaseSessionWrapper()
	{
		return GetServiceDatabaseSessionWrapper(Guid.Empty, SqlConnectionRetries);
	}

	internal DbSessionWrapper GetServiceDatabaseSessionWrapper(Guid partitionId, int retries = -1)
	{
		if (SPGlobal.IsSPO)
		{
			ULS.SendTraceTag(23200780u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Should not use service DB in SPO for partition {0}", partitionId.ToString());
			return null;
		}
		if (retries < 0)
		{
			retries = SqlConnectionRetries;
		}
		DbSessionWrapper dbSessionWrapper = new DbSessionWrapper(database.SqlSession, retries, this);
		dbSessionWrapper.PartitionId = partitionId;
		dbSessionWrapper.ServiceDatabase = database;
		return dbSessionWrapper;
	}

	internal DbSessionWrapper GetCachingDatabaseSessionWrapper()
	{
		if (!SPGlobal.IsSPO)
		{
			return GetServiceDatabaseSessionWrapper(Guid.Empty);
		}
		SPContentDatabase rootContentDatabase = DbObjectFactory.GetRootContentDatabase();
		if (rootContentDatabase == null)
		{
			ULS.SendTraceTag(7886560u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "RootCotent DB is needed but cannot be found.");
			return null;
		}
		return new DbSessionWrapper(rootContentDatabase.SqlSession, SqlConnectionRetries, this, "bcs");
	}

	private void DeleteExtensionData()
	{
		if (!BdcDatabaseExtension.IsExtensionEnabled())
		{
			return;
		}
		ULS.SendTraceTag(5570977u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting all BCS extension data from Content DBs");
		foreach (SPContentDatabase item in DbObjectFactory.GetAllServiceDataDsn())
		{
			if (item.Status == SPObjectStatus.Online)
			{
				try
				{
					BdcDatabaseExtension.CleanData(item);
					ULS.SendTraceTag(5570978u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleted BCS extension data from Content DB : {0}", item.Name);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(7369109u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Failed to access DB '" + item.Name + "'; exception is: " + ex.ToString());
				}
			}
		}
	}

	private void GrantContentDbAccess(SecurityIdentifier identifier)
	{
		foreach (SPContentDatabase allExtensionEnabledDatabase in DbObjectFactory.GetAllExtensionEnabledDatabases())
		{
			allExtensionEnabledDatabase.GrantAccess(identifier, "SPDataAccess");
		}
	}

	private bool IsPartitionExistingInServiceDb(Guid partitionId)
	{
		Guid[] partitionIds = GetPartitionIds(FetchingDataMode.ServiceDBTenantsOnly);
		return partitionIds.Contains(partitionId);
	}

	private Guid[] GetPartitionIds(FetchingDataMode mode)
	{
		List<Guid> list = new List<Guid>();
		if (mode != FetchingDataMode.ServiceDBTenantsOnly)
		{
			foreach (SPContentDatabase item in DbObjectFactory.GetAllServiceDataDsn())
			{
				try
				{
					if (item.Status == SPObjectStatus.Online)
					{
						list.AddRange(SPServiceDataMap.GetServiceDataSubscription(ServiceExtensionType.BDC, item));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7369107u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "Failed to access DB '" + item.Name + "'; exception is: " + ex.ToString());
				}
			}
			if (mode == FetchingDataMode.MinDBTenantsOnly || (mode == FetchingDataMode.All && IsMigratedToContentDB))
			{
				return list.Distinct().ToArray();
			}
		}
		List<Guid> list2 = new List<Guid>();
		List<Guid> list3 = new List<Guid>();
		if (database != null)
		{
			list3.AddRange(GetAllPartitionIdsInternal(GetServiceDatabaseSessionWrapper()));
		}
		switch (mode)
		{
		case FetchingDataMode.MigratedTenantsOnly:
			list2.AddRange(list3.Intersect(list));
			break;
		case FetchingDataMode.NonMigratedTenantsOnly:
			list2.AddRange(list3.Except(list));
			break;
		case FetchingDataMode.ServiceDBTenantsOnly:
			list2.AddRange(list3);
			break;
		case FetchingDataMode.All:
			list2.AddRange(list3);
			list2.AddRange(list);
			break;
		}
		return list2.Distinct().ToArray();
	}

	private Guid[] GetPartitionIds(string fetchingDataMode)
	{
		FetchingDataMode mode = (FetchingDataMode)Enum.Parse(typeof(FetchingDataMode), fetchingDataMode, ignoreCase: true);
		return GetPartitionIds(mode);
	}

	private void InvalidateCache(Guid partitionId)
	{
		DbSessionWrapper cachingDatabaseSessionWrapper = GetCachingDatabaseSessionWrapper();
		ApplicationRegistryAccessor.Value.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AllCaches | MetadataObjectConstants.CacheLineSelector.DatabaseBackedMetadataCatalogCache, partitionId, cachingDatabaseSessionWrapper);
	}
}
