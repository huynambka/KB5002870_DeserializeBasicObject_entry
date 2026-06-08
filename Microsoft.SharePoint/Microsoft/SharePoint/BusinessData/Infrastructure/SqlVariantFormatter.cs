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

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200361D RID: 13853
	internal static class SqlVariantFormatter
	{
		// Token: 0x0602036F RID: 131951 RVA: 0x00B29F70 File Offset: 0x00B28170
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public static object FromSqlVariant(object sqlVariantParameterValue)
		{
			if (sqlVariantParameterValue is DBNull)
			{
				return null;
			}
			DateTime? dateTime = sqlVariantParameterValue as DateTime?;
			if (dateTime != null)
			{
				return DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc);
			}
			if (sqlVariantParameterValue is long || sqlVariantParameterValue is int || sqlVariantParameterValue is short || sqlVariantParameterValue is byte || sqlVariantParameterValue is bool || sqlVariantParameterValue is double || sqlVariantParameterValue is decimal || sqlVariantParameterValue is float || sqlVariantParameterValue is string || sqlVariantParameterValue is Guid)
			{
				return sqlVariantParameterValue;
			}
			byte[] array = sqlVariantParameterValue as byte[];
			if (array != null)
			{
				MemoryStream memoryStream = new MemoryStream(array);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(SqlVariantFormatter.expectedTypes), false, null);
				SqlVariantFormatter.securityPermission.Assert();
				try
				{
					sqlVariantParameterValue = binaryFormatter.Deserialize(memoryStream);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				return sqlVariantParameterValue;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SqlVariantFormatter_cs0"), new object[] { sqlVariantParameterValue.GetType().FullName }));
		}

		// Token: 0x06020370 RID: 131952 RVA: 0x00B2A094 File Offset: 0x00B28294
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
			if (dateTime != null)
			{
				return dateTime.Value.ToUniversalTime();
			}
			if (objectToBeSavedAsSqlVariant is long || objectToBeSavedAsSqlVariant is int || objectToBeSavedAsSqlVariant is short || objectToBeSavedAsSqlVariant is byte || objectToBeSavedAsSqlVariant is bool || objectToBeSavedAsSqlVariant is double || objectToBeSavedAsSqlVariant is decimal || objectToBeSavedAsSqlVariant is float || text != null || objectToBeSavedAsSqlVariant is Guid)
			{
				return objectToBeSavedAsSqlVariant;
			}
			if (!(objectToBeSavedAsSqlVariant is sbyte) && !(objectToBeSavedAsSqlVariant is ushort) && !(objectToBeSavedAsSqlVariant is uint) && !(objectToBeSavedAsSqlVariant is ulong) && !objectToBeSavedAsSqlVariant.GetType().IsSerializable)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SqlVariantFormatter_cs1"), new object[] { objectToBeSavedAsSqlVariant.GetType().FullName }));
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			SqlVariantFormatter.securityPermission.Assert();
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

		// Token: 0x0401A518 RID: 107800
		private static readonly Type[] expectedTypes = new Type[]
		{
			typeof(CommandType),
			typeof(DbAuthenticationMode),
			typeof(Microsoft.SharePoint.BusinessData.SystemSpecific.Db.DbAccessProvider),
			typeof(HttpAuthenticationMode)
		};

		// Token: 0x0401A519 RID: 107801
		private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);
	}
}
