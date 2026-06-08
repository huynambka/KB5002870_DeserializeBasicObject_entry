using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Infrastructure.Security;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal static class SqlVariantFormatter
{
	private static readonly Type[] expectedTypes = new Type[4]
	{
		typeof(CommandType),
		typeof(DbAuthenticationMode),
		typeof(Microsoft.SharePoint.BusinessData.SystemSpecific.Db.DbAccessProvider),
		typeof(HttpAuthenticationMode)
	};

	private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public static object FromSqlVariant(object sqlVariantParameterValue)
	{
		if (sqlVariantParameterValue is DBNull)
		{
			return null;
		}
		DateTime? dateTime = sqlVariantParameterValue as DateTime?;
		if (dateTime.HasValue)
		{
			return DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc);
		}
		if (sqlVariantParameterValue is long || sqlVariantParameterValue is int || sqlVariantParameterValue is short || sqlVariantParameterValue is byte || sqlVariantParameterValue is bool || sqlVariantParameterValue is double || sqlVariantParameterValue is decimal || sqlVariantParameterValue is float || sqlVariantParameterValue is string || sqlVariantParameterValue is Guid)
		{
			return sqlVariantParameterValue;
		}
		if (sqlVariantParameterValue is byte[] buffer)
		{
			MemoryStream serializationStream = new MemoryStream(buffer);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(expectedTypes), allowAllEnums: false, null);
			securityPermission.Assert();
			try
			{
				sqlVariantParameterValue = binaryFormatter.Deserialize(serializationStream);
				return sqlVariantParameterValue;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SqlVariantFormatter_cs0"), new object[1] { sqlVariantParameterValue.GetType().FullName }));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public static object ToSqlVariant(object objectToBeSavedAsSqlVariant)
	{
		if (objectToBeSavedAsSqlVariant == null)
		{
			return DBNull.Value;
		}
		string text = objectToBeSavedAsSqlVariant as string;
		if (text != null && text.Length > DbObjectFactory.Value.MaxVariantStringSize)
		{
			throw new ArgumentOutOfRangeException("objectToBeSavedAsSqlVariant");
		}
		DateTime? dateTime = objectToBeSavedAsSqlVariant as DateTime?;
		if (dateTime.HasValue)
		{
			return dateTime.Value.ToUniversalTime();
		}
		if (objectToBeSavedAsSqlVariant is long || objectToBeSavedAsSqlVariant is int || objectToBeSavedAsSqlVariant is short || objectToBeSavedAsSqlVariant is byte || objectToBeSavedAsSqlVariant is bool || objectToBeSavedAsSqlVariant is double || objectToBeSavedAsSqlVariant is decimal || objectToBeSavedAsSqlVariant is float || text != null || objectToBeSavedAsSqlVariant is Guid)
		{
			return objectToBeSavedAsSqlVariant;
		}
		if (objectToBeSavedAsSqlVariant is sbyte || objectToBeSavedAsSqlVariant is ushort || objectToBeSavedAsSqlVariant is uint || objectToBeSavedAsSqlVariant is ulong || objectToBeSavedAsSqlVariant.GetType().IsSerializable)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			securityPermission.Assert();
			try
			{
				binaryFormatter.Serialize(memoryStream, objectToBeSavedAsSqlVariant);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			memoryStream.Close();
			byte[] buffer = memoryStream.GetBuffer();
			if (buffer.Length > DbObjectFactory.Value.MaxVariantByteArraySize)
			{
				throw new ArgumentOutOfRangeException("objectToBeSavedAsSqlVariant");
			}
			return buffer;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SqlVariantFormatter_cs1"), new object[1] { objectToBeSavedAsSqlVariant.GetType().FullName }));
	}
}
