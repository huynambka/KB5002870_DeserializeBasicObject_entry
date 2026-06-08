using System;
using System.Data.SqlClient;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class MethodInstanceBuilder : MetadataObjectBuilder
{
	private const string ColNameMethodId = "MethodId";

	private const string ColNameReturnTypeDescriptorId = "ReturnTypeDescriptorId";

	private const string ColNameMethodInstanceType = "Type";

	private static Type methodInstanceDotNetType = typeof(MethodInstance);

	private static FieldInfo methodIdField = methodInstanceDotNetType.GetField("methodId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo returnTypeDescriptorIdField = methodInstanceDotNetType.GetField("returnTypeDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo methodInstanceTypeField = methodInstanceDotNetType.GetField("methodInstanceType", BindingFlags.Instance | BindingFlags.NonPublic);

	internal MethodInstanceBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, SqlDataReader sqlReader)
	{
		base.MaterializeInto(s, sqlReader);
		if ((int)sqlReader["MethodId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "MethodId");
		}
		uint num = Convert.ToUInt32((int)sqlReader["MethodId"]);
		methodIdField.SetValue(s, num);
		if ((int)sqlReader["ReturnTypeDescriptorId"] < 1)
		{
			throw new InvalidMetadataObjectException(s, "ReturnTypeDescriptorId");
		}
		uint num2 = Convert.ToUInt32((int)sqlReader["ReturnTypeDescriptorId"]);
		returnTypeDescriptorIdField.SetValue((MethodInstance)s, num2);
		int num3 = Convert.ToInt32((byte)sqlReader["Type"]);
		if (Enum.IsDefined(typeof(MethodInstanceType), num3))
		{
			methodInstanceTypeField.SetValue(s, Enum.ToObject(typeof(MethodInstanceType), num3));
			ValidateReturnTypeDescriptorId((MethodInstance)s);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987640u, ULSCat.msoulscat_SPS_BusinessData, "Materialized MethodInstance fields");
			}
			return;
		}
		throw new InvalidMetadataObjectException(s, "MethodInstanceType");
	}

	protected virtual void ValidateReturnTypeDescriptorId(MethodInstance mi)
	{
		TypeDescriptor returnTypeDescriptor = mi.GetReturnTypeDescriptor();
		if (returnTypeDescriptor.GetParameter().Direction == DirectionType.In)
		{
			throw new InvalidMetadataObjectException(returnTypeDescriptor, "Parameter");
		}
		if (returnTypeDescriptor.GetParameter().GetMethod() != mi.GetMethod())
		{
			throw new InvalidMetadataObjectException(returnTypeDescriptor, "Parameter");
		}
	}
}
