using Application.DTOs.AddressDtos;
using Domain.Entities.Addresss;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mapper
{
    public static class AddressMapper
    {
        public static AddressDto ToDto(this Address address)
        {
            return new AddressDto
            {
                Street = address.Street,
                City = address.City,
                State = address.State,
                Country = address.Country,
                ZipCode = address.ZipCode
            };
        }

        public static Address ToEntity(this AddressDto dto)
        {
            return new Address(dto.Street, dto.City, dto.State, dto.Country, dto.ZipCode);
        }
    }

}
