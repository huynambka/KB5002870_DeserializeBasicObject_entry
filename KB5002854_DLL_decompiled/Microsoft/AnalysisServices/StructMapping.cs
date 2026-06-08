using System.Collections;

namespace Microsoft.AnalysisServices;

internal sealed class StructMapping : TypeMapping
{
	internal NameTable elements;

	internal NameTable attributes;

	internal ArrayList members;

	public ArrayList Members => members;

	public StructMapping()
	{
		elements = new NameTable();
		attributes = new NameTable();
		members = new ArrayList();
	}

	public MemberMapping GetElement(string name, string ns)
	{
		return (MemberMapping)elements[name, ns];
	}

	internal void AddMember(string name, string ns, MemberMapping member)
	{
		MemberMapping memberMapping = (MemberMapping)elements[name, ns];
		if (memberMapping != null)
		{
			members.Remove(memberMapping);
		}
		elements[name, ns] = member;
		members.Add(member);
	}
}
