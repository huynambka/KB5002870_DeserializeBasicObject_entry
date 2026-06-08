using System;
using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class LastTypeSelector : ChildSelector
{
	public LastTypeSelector()
		: base(PseudoClassNames.NthLastOfType)
	{
	}

	public override bool Match(IElement element)
	{
		IElement parentElement = element.ParentElement;
		if (parentElement != null)
		{
			int num = Math.Sign(_step);
			int num2 = 0;
			for (int num3 = parentElement.ChildNodes.Length - 1; num3 >= 0; num3--)
			{
				if (parentElement.ChildNodes[num3] is IElement element2 && element2.NodeName.Is(element.NodeName))
				{
					num2++;
					if (element2 == element)
					{
						int num4 = num2 - _offset;
						if (num4 != 0)
						{
							if (Math.Sign(num4) == num)
							{
								return num4 % _step == 0;
							}
							return false;
						}
						return true;
					}
				}
			}
		}
		return false;
	}
}
