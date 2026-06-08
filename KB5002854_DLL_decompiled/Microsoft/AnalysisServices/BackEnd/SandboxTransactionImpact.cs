using System.Collections;
using System.Collections.Generic;
using System.Text;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class SandboxTransactionImpact : IEnumerable<ObjectPathImpactItem>, IEnumerable
{
	private List<ObjectPathImpactItem> impact;

	public bool IsEmpty => impact.Count == 0;

	internal bool IsExternal { get; set; }

	public IEnumerator<ObjectPathImpactItem> GetEnumerator()
	{
		return impact.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return impact.GetEnumerator();
	}

	public void Clear()
	{
		impact.Clear();
	}

	public static SandboxTransactionImpact CreateUnknownImpact()
	{
		SandboxTransactionImpact sandboxTransactionImpact = new SandboxTransactionImpact();
		sandboxTransactionImpact.AddUnknown();
		return sandboxTransactionImpact;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("SandboxTransactionImpact");
		using (IEnumerator<ObjectPathImpactItem> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ObjectPathImpactItem current = enumerator.Current;
				stringBuilder.AppendLine(((object)current).ToString());
			}
		}
		return stringBuilder.ToString();
	}

	internal void Add(ObjectPathImpactItem item)
	{
		impact.Add(item);
	}

	internal void AddRange(IEnumerable<ObjectPathImpactItem> items)
	{
		impact.AddRange(items);
	}

	internal void AddUnknown()
	{
		impact.Add(GetImpactItemUnknown());
	}

	internal static ObjectPathImpactItem GetImpactItemUnknown()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new ObjectPathImpactItem((ImpactType)3, ObjectPath.Root, ObjectPath.Root);
	}

	internal static bool IsUnknownImpact(ObjectPathImpactItem impactItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (impactItem == null)
		{
			return false;
		}
		if ((int)impactItem.Type != 3)
		{
			return false;
		}
		if (impactItem.PreviousPath != (ObjectPath)null && impactItem.PreviousPath.Equals(ObjectPath.Root) && impactItem.Path != (ObjectPath)null && impactItem.Path.Equals(ObjectPath.Root))
		{
			return true;
		}
		if (impactItem.Match((ImpactType)3, new string[0]))
		{
			return true;
		}
		return false;
	}

	internal SandboxTransactionImpact()
	{
		impact = new List<ObjectPathImpactItem>();
	}

	internal SandboxTransactionImpact(bool isExternal)
		: this()
	{
		IsExternal = isExternal;
	}
}
