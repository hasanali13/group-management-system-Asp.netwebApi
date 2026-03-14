using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Application.Bookings.Commands.CreateBooking;
using GroupBooking.Application.Bookings.Commands.UpdateBooking;
using GroupBooking.Application.Customers.Commands.CreateCustomer;
using GroupBooking.Application.Customers.Commands.UpdateCustomer;
using GroupBooking.Application.GroupBookings.Commands.CreateGroupBooking;
using GroupBooking.Application.GroupBookings.Commands.UpdateGroupBooking;
using GroupBooking.Application.Passengers.Commands.CreatePassenger;
using GroupBooking.Application.Passengers.Commands.UpdatePassenger;
using GroupBooking.Application.Employees.Commands.CreateEmployee;
using GroupBooking.Application.Employees.Commands.UpdateEmployee;
using GroupBooking.Application.UmrahPackages.Commands.CreateUmrahPackage;
using GroupBooking.Application.UmrahPackages.Commands.UpdateUmrahPackage;
using GroupBooking.Domain.Entities;

namespace GroupBooking.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Booking
        CreateMap<Booking, BookingDto>()
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));
        CreateMap<CreateBookingCommand, Booking>();
        CreateMap<UpdateBookingCommand, Booking>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));

        // Customer
        CreateMap<Customer, CustomerDto>()
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.CustomerType, opt => opt.MapFrom(s => s.CustomerType.ToString()))
            .ForMember(d => d.PreferredContact, opt => opt.MapFrom(s => s.PreferredContact.ToString()));
        CreateMap<CreateCustomerCommand, Customer>();
        CreateMap<UpdateCustomerCommand, Customer>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));

        // GroupBooking
        CreateMap<GroupBookingEntity, GroupBookingDto>()
            .ForMember(d => d.GroupType, opt => opt.MapFrom(s => s.GroupType.ToString()))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));
        CreateMap<CreateGroupBookingCommand, GroupBookingEntity>();
        CreateMap<UpdateGroupBookingCommand, GroupBookingEntity>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));

        // Passenger
        CreateMap<Passenger, PassengerDto>()
            .ForMember(d => d.VisaType, opt => opt.MapFrom(s => s.VisaType.ToString()))
            .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));
        CreateMap<CreatePassengerCommand, Passenger>();
        CreateMap<UpdatePassengerCommand, Passenger>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));

        // Employee
        CreateMap<Employee, EmployeeDto>()
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));
        CreateMap<CreateEmployeeCommand, Employee>();
        CreateMap<UpdateEmployeeCommand, Employee>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));

        // UmrahPackage
        CreateMap<UmrahPackage, UmrahPackageDto>();
        CreateMap<CreateUmrahPackageCommand, UmrahPackage>();
        CreateMap<UpdateUmrahPackageCommand, UmrahPackage>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));
    }
}
