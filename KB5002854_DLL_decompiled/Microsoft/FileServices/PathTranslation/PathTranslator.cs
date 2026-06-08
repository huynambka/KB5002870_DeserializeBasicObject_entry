using System;
using System.Collections.Generic;

namespace Microsoft.FileServices.PathTranslation;

internal static class PathTranslator
{
	public static readonly IReadOnlyList<PathTranslationStep> DefaultSteps = Array.AsReadOnly(new PathTranslationStep[13]
	{
		new BlockODataValueOptionPathTranslationStep(),
		new BlockInternalOperationsPathTranslationStep(),
		new Force303PathTranslationStep(),
		new ConvertKeyAsSegmentPathTranslationStep(),
		new ReplaceOperationNamespacePathTranslationStep(),
		new RemoveMePathTranslationStep(),
		new AccessRootItemPathTranslationStep(),
		new ChildAccessPathTranslationStep(),
		new PathAccessPathTranslationStep(),
		new UploadSessionPathTranslationStep(),
		new PutItemPathTranslationStep(),
		new AddMePathTranslationStep(),
		new AdjustQueryStringParametersTranslationStep()
	});

	public static void Translate(PathTranslatorState state, IEnumerable<PathTranslationStep> steps)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		state.Segments = CreateSegments(state.Path);
		if (steps != null)
		{
			foreach (PathTranslationStep step in steps)
			{
				step.Translate(state);
			}
		}
		state.TranslatedPath = string.Join("/", state.Segments);
	}

	private static LinkedList<string> CreateSegments(string path)
	{
		LinkedList<string> linkedList = new LinkedList<string>();
		if (!string.IsNullOrEmpty(path))
		{
			bool flag = false;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < path.Length; i++)
			{
				switch (path[i])
				{
				case '/':
					if (num2 == 0 && !flag)
					{
						if (num != i)
						{
							linkedList.AddLast(path.Substring(num, i - num));
						}
						num = i + 1;
					}
					break;
				case ':':
					linkedList.AddLast(path.Substring(num, i - num));
					num = i + 1;
					flag = !flag;
					break;
				case '(':
					if ((linkedList.Count == 0 || !linkedList.Last.Value.Equals("children", StringComparison.Ordinal)) && !flag)
					{
						num2++;
					}
					break;
				case ')':
					if ((linkedList.Count == 0 || !linkedList.Last.Value.Equals("children", StringComparison.Ordinal)) && !flag)
					{
						num2--;
					}
					break;
				}
			}
			if (num < path.Length)
			{
				linkedList.AddLast(path.Substring(num));
			}
		}
		return linkedList;
	}
}
