using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.IdentityAddress
{
	public class AddressDto
	{
		[Required]
		public string FName { get; set; }
		[Required]
		public string LName { get; set; }
		[Required]
		public string Street { get; set; }
		[Required]
		public string City { get; set; }
		[Required]
		public string Country { get; set; }

	}
}
