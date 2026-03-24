using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.OrderModule
{
	public enum OrderStatus
	{
		[EnumMember(Value ="Pending")]
		Pending,
		[EnumMember(Value = "PayementSucceded")]
		PayementSucceded,
		[EnumMember(Value = "PayementFailed")]
		PayementFailed
	}
}
