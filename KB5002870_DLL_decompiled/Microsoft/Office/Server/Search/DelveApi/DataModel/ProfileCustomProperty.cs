using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public abstract class ProfileCustomProperty : IVersionable<ProfileCustomProperty>
{
	[DataContract]
	public abstract class CustomPropertyBase<TValue> : ProfileCustomProperty
	{
		protected const string booleanType = "boolean";

		protected const string dateTimeType = "dateTime";

		protected const string multiValueString = "multiValueString";

		protected const string numberType = "number";

		protected const string personType = "person";

		protected const string stringType = "string";

		[DataMember]
		public TValue Value { get; set; }
	}

	[DataContract]
	public sealed class Boolean : CustomPropertyBase<bool>
	{
		[DataMember]
		public override string Type => "boolean";
	}

	public sealed class DateTime : CustomPropertyBase<ProfileDateTime>
	{
		[DataMember]
		public override string Type => "dateTime";
	}

	public sealed class Number : CustomPropertyBase<double>
	{
		[DataMember]
		public override string Type => "number";
	}

	public sealed class BigInteger : CustomPropertyBase<long>
	{
		[DataMember]
		public override string Type => "number";
	}

	public sealed class Person : CustomPropertyBase<User>
	{
		[DataMember]
		public override string Type => "person";
	}

	public sealed class String : CustomPropertyBase<string>
	{
		[DataMember]
		public override string Type => "string";

		[DataMember]
		public string StringType { get; set; }
	}

	public sealed class MultiValueString : CustomPropertyBase<string[]>
	{
		[DataMember]
		public override string Type => "multiValueString";
	}

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public bool IsEdited { get; set; }

	[DataMember]
	public abstract string Type { get; }

	public ProfileCustomProperty ToVersion(int version)
	{
		return this;
	}
}
