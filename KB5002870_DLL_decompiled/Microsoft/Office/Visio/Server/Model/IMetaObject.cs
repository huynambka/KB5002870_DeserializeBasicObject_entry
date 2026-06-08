namespace Microsoft.Office.Visio.Server.Model;

internal interface IMetaObject
{
	Entry ValueEntry { get; }

	object GetValue(MetaProperty property);

	void SetValue(MetaProperty property, object value);
}
