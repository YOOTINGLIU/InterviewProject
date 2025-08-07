using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Extensions
{
    public static class IEnumerableExtensions
    {
        /// <summary>
    /// 取得當中範圍數量 以10為倍數 1~10 11~20類推
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="enumerable"></param>
    /// <param name="index"></param>
    /// <returns></returns>
        public static IEnumerable<T> GetRangeByIndex<T>(this IEnumerable<T> enumerable, int index)
        {
            int rangeSize = 10;

            int startIndex = (index - 1) * rangeSize;
            int endIndex = startIndex + rangeSize - 1;

            if (startIndex < 0)
                startIndex = 0;

            if (endIndex >= enumerable.Count())
                endIndex = enumerable.Count() - 1;

            return enumerable.Skip(startIndex).Take(endIndex - startIndex + 1);
        }

    }
}
