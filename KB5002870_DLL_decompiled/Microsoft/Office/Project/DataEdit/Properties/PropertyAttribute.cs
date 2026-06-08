using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.DataEdit.Properties;

internal sealed class PropertyAttribute : Attribute
{
	public string SQLName;

	public uint PID;

	public int Entity;

	public ConversionType ConvType;

	public Security.FieldGroupID Groups;

	public Type PropType;

	public PropertyAttribute(string sqlname, uint pid, int entity, ConversionType convtype, Security.FieldGroupID groups, Type proptype)
	{
		SQLName = sqlname;
		PID = pid;
		Entity = entity;
		ConvType = convtype;
		Groups = groups;
		PropType = proptype;
	}
}
