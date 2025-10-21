using MIMETAWebAPI.Application.CreditInversion.DTO;
using MIMETAWebAPI.Application.CreditInversion.Interface;
using MIMETAWebAPI.Application.Utils.Interfaces;
using MIMETAWebAPI.Domain.Entities.CreditInversion.Customer;
using MIMETAWebAPI.Domain.Enums;
using MIMETAWebAPI.Domain.Repository.CreditInversion;

namespace MIMETAWebAPI.Application.CreditInversion.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ICustomerCodeGenerator _customerCodeGenerator;

        public CustomerService(ICustomerRepository customerRepository, ICustomerCodeGenerator customerCodeGenerator)
        {
            _customerRepository = customerRepository;
            _customerCodeGenerator = customerCodeGenerator;
        }

        public async Task<Customer?> GetByIdAsync(int customerId)
        {
            return await _customerRepository.GetByIdAsync(customerId);
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _customerRepository.GetAllAsync();
        }

        public async Task<Customer> CreateAsync(SaveChangesDto? dto, int userId, int? agencyId = null)
        {
            var customerCode = await _customerCodeGenerator.GenerateUniqueCustomerCodeAsync(
                agencyId, dto.CustomerType
            );

            var customer = new Customer
            {
                CustomerCode = customerCode,
                CustomerType = dto.CustomerType,
                State = IsDtoComplete(dto) ? CustomerState.Active : CustomerState.Incomplete,
                IdUserCreated = userId,
                AgencyId = agencyId,
                NIT = dto.CustomerNIT,

                FullName = dto.CustomerFullName,
                BirthDate = dto.CustomerBirthDate,
                Nationality = dto.CustomerNationality,
                OtherNationality = dto.CustomerOtherNationality,

                LegalName = dto.CustomerLegalName,
                CommercialName = dto.CustomerCommercialName,
                ConstitutionDate = dto.CustomerConstitutionDate,
                RegistrationNumber = dto.CustomerRegistrationNumber,
                Folio = dto.CustomerFolio,
                Book = dto.CustomerBook,
                CommercialPatentNumber = dto.CustomerCommercialPatentNumber,
                CompanyPatentNumber = dto.CustomerCompanyPatentNumber,

                CustomerIdentification = new CustomerIdentification
                {
                    DocumentType = dto.CustomerDocumentType,
                    DocumentNumber = dto.CustomerDocumentNumber,
                    DocumentDepartment = dto.CustomerDocumentDepartment,
                    DocumentMunicipality = dto.CustomerDocumentMunicipality,
                    DocumentCountry = dto.CustomerDocumentCountry,
                    InstitutionDocumentId = dto.CustomerDocumentInstitution,
                    CivilStateDocument = dto.CustomerCivilStateDocument,
                    CivilState = dto.CustomerCivilState,
                    Gender = dto.CustomerGender
                },

                CustomerResidence = new CustomerResidence
                {
                    ResidenceAddress = dto.CustomerResidenceAddress,
                    ResidenceType = dto.CustomerResidenceType,
                    ResidenceDepartment = dto.CustomerResidenceDepartment,
                    ResidenceMunicipality = dto.CustomerResidenceMunicipality,
                    ResidenceTime = dto.CustomerResidenceTime,
                    ResidenceTimeUnit = dto.CustomerResidenceTimeUnit,
                    ResidenceLatitude = dto.CustomerResidenceLatitude,
                    ResidenceLongitude = dto.CustomerResidenceLongitude
                }
            };

            return await _customerRepository.CreateAsync(customer);
        }

        public async Task<bool> DeleteAsync(int customerId)
        {
            return await _customerRepository.DeleteAsync(customerId);
        }

        public async Task<Customer> SaveChangesAsync(int? customerId, SaveChangesDto? dto, int userId, int? agencyId = null)
        {
            if (!customerId.HasValue)
            {
                return await CreateAsync(dto, userId, agencyId);
            }
            TimeZoneInfo guatemalaZone = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
            var existingCustomer = await _customerRepository.GetByIdAsync(customerId.Value);
            if (existingCustomer == null)
                throw new KeyNotFoundException("Cliente no encontrado");


            if (dto.CustomerType != null)
            {
                string newTypeCode = dto.CustomerType?.ToUpper() switch
                {
                    "I" => "01",
                    "J" => "02",
                    _ => throw new ArgumentException("Tipo de cliente inválido.")
                };

                var baseCode = existingCustomer.CustomerCode[..^2];
                existingCustomer.CustomerCode = baseCode + newTypeCode;

                if (dto.CustomerType == CustomerType.Individual)
                {
                    existingCustomer.LegalName = null;
                    existingCustomer.CommercialName = null;
                    existingCustomer.ConstitutionDate = null;
                    existingCustomer.RegistrationNumber = null;
                    existingCustomer.Folio = null;
                    existingCustomer.Book = null;
                    existingCustomer.CommercialPatentNumber = null;
                    existingCustomer.CompanyPatentNumber = null;

                    if (dto.CustomerFullName != null)
                        existingCustomer.FullName = dto.CustomerFullName;

                    if (dto.CustomerNationality != null)
                        existingCustomer.Nationality = dto.CustomerNationality;

                    if (dto.CustomerOtherNationality != null)
                        existingCustomer.OtherNationality = dto.CustomerOtherNationality;

                    if (dto.CustomerBirthDate.HasValue)
                        existingCustomer.BirthDate = dto.CustomerBirthDate.Value;
                }
                else if (dto.CustomerType == CustomerType.Juridico) 
                {
                    existingCustomer.FullName = null;
                    existingCustomer.BirthDate = null;
                    existingCustomer.Nationality = null;
                    existingCustomer.OtherNationality = null;

                    if (dto.CustomerLegalName != null)
                        existingCustomer.LegalName = dto.CustomerLegalName;

                    if (dto.CustomerCommercialName != null)
                        existingCustomer.CommercialName = dto.CustomerCommercialName;

                    if (dto.CustomerConstitutionDate.HasValue)
                        existingCustomer.ConstitutionDate = dto.CustomerConstitutionDate.Value;

                    if (dto.CustomerRegistrationNumber != null)
                        existingCustomer.RegistrationNumber = dto.CustomerRegistrationNumber;

                    if (dto.CustomerFolio != null)
                        existingCustomer.Folio = dto.CustomerFolio;

                    if (dto.CustomerBook != null)
                        existingCustomer.Book = dto.CustomerBook;

                    if (dto.CustomerCommercialPatentNumber != null)
                        existingCustomer.CommercialPatentNumber = dto.CustomerCommercialPatentNumber;

                    if (dto.CustomerCompanyPatentNumber != null)
                        existingCustomer.CompanyPatentNumber = dto.CustomerCompanyPatentNumber;
                }

                existingCustomer.CustomerType = dto.CustomerType;
                existingCustomer.NIT = dto.CustomerNIT;
            }

            if (existingCustomer.CustomerIdentification == null)
            {
                existingCustomer.CustomerIdentification = new CustomerIdentification
                {
                    DocumentType = dto.CustomerDocumentType,
                    DocumentNumber = dto.CustomerDocumentNumber,
                    DocumentDepartment = dto.CustomerDocumentDepartment,
                    DocumentMunicipality = dto.CustomerDocumentMunicipality,
                    DocumentCountry = dto.CustomerDocumentCountry,
                    CivilStateDocument = dto.CustomerCivilStateDocument,
                    CivilState = dto.CustomerCivilState,
                    InstitutionDocumentId = dto.CustomerDocumentInstitution,
                    Gender = dto.CustomerGender
                };
            }
            else
            {
                var identification = existingCustomer.CustomerIdentification;
                if (dto.CustomerDocumentType != null)
                    identification.DocumentType = dto.CustomerDocumentType;
                if (dto.CustomerDocumentNumber != null)
                    identification.DocumentNumber = dto.CustomerDocumentNumber;
                if (dto.CustomerDocumentDepartment != null)
                    identification.DocumentDepartment = dto.CustomerDocumentDepartment;
                if (dto.CustomerDocumentMunicipality != null)
                    identification.DocumentMunicipality = dto.CustomerDocumentMunicipality;
                if (dto.CustomerCivilStateDocument != null)
                    identification.CivilStateDocument = dto.CustomerCivilStateDocument;
                if (dto.CustomerCivilState != null)
                    identification.CivilState = dto.CustomerCivilState;
                if (dto.CustomerGender != null)
                    identification.Gender = dto.CustomerGender;
                if (dto.CustomerDocumentCountry != null)
                    identification.DocumentCountry = dto.CustomerDocumentCountry;
                if (dto.CustomerDocumentInstitution != null)
                    identification.InstitutionDocumentId = dto.CustomerDocumentInstitution;

                identification.DateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);
            }

            if (existingCustomer.CustomerResidence == null)
            {
                existingCustomer.CustomerResidence = new CustomerResidence
                {
                    ResidenceAddress = dto.CustomerResidenceAddress,
                    ResidenceType = dto.CustomerResidenceType,
                    ResidenceDepartment = dto.CustomerResidenceDepartment,
                    ResidenceMunicipality = dto.CustomerResidenceMunicipality,
                    ResidenceTime = dto.CustomerResidenceTime,
                    ResidenceTimeUnit = dto.CustomerResidenceTimeUnit,
                    ResidenceLatitude = dto.CustomerResidenceLatitude,
                    ResidenceLongitude = dto.CustomerResidenceLongitude
                };
            }
            else
            {
                var residence = existingCustomer.CustomerResidence;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceAddress))
                    residence.ResidenceAddress = dto.CustomerResidenceAddress;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceType))
                    residence.ResidenceType = dto.CustomerResidenceType;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceDepartment))
                    residence.ResidenceDepartment = dto.CustomerResidenceDepartment;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceMunicipality))
                    residence.ResidenceMunicipality = dto.CustomerResidenceMunicipality;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceTime))
                    residence.ResidenceTime = dto.CustomerResidenceTime;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceTimeUnit))
                    residence.ResidenceTimeUnit = dto.CustomerResidenceTimeUnit;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceLatitude))
                    residence.ResidenceLatitude = dto.CustomerResidenceLatitude;

                if (!string.IsNullOrWhiteSpace(dto.CustomerResidenceLongitude))
                    residence.ResidenceLongitude = dto.CustomerResidenceLongitude;

                residence.DateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);
            }

            existingCustomer.State = IsDtoComplete(dto)
                ? CustomerState.Active
                : CustomerState.Incomplete;
            existingCustomer.IdUserModified = userId;

            existingCustomer.DateModified = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, guatemalaZone);

            return await _customerRepository.UpdateAsync(existingCustomer);
        }

        private bool IsDtoComplete(SaveChangesDto dto)
        {
            if (string.IsNullOrEmpty(dto.CustomerType))
                return false;

            if (/*string.IsNullOrEmpty(dto.CustomerNIT)
                ||*/ string.IsNullOrEmpty(dto.CustomerDocumentType)
                || string.IsNullOrEmpty(dto.CustomerDocumentNumber)
                || string.IsNullOrEmpty(dto.CustomerDocumentDepartment)
                || string.IsNullOrEmpty(dto.CustomerDocumentMunicipality)
                || string.IsNullOrEmpty(dto.CustomerDocumentCountry)
                || !dto.CustomerDocumentInstitution.HasValue
                || string.IsNullOrEmpty(dto.CustomerCivilStateDocument)
                || string.IsNullOrEmpty(dto.CustomerCivilState)
                || string.IsNullOrEmpty(dto.CustomerGender)
                || string.IsNullOrEmpty(dto.CustomerResidenceAddress)
                || string.IsNullOrEmpty(dto.CustomerResidenceDepartment)
                || string.IsNullOrEmpty(dto.CustomerResidenceMunicipality)
                || string.IsNullOrEmpty(dto.CustomerResidenceTime)
                || string.IsNullOrEmpty(dto.CustomerResidenceTimeUnit)
                || string.IsNullOrEmpty(dto.CustomerResidenceLatitude)
                || string.IsNullOrEmpty(dto.CustomerResidenceLongitude))
            {
                return false;
            }

            if (dto.CustomerType == CustomerType.Individual) 
            {
                return !string.IsNullOrEmpty(dto.CustomerFullName)
                    && dto.CustomerBirthDate.HasValue
                    && !string.IsNullOrEmpty(dto.CustomerNationality);
            }
            else if (dto.CustomerType == CustomerType.Juridico)
            {
                return !string.IsNullOrEmpty(dto.CustomerLegalName)
                    && !string.IsNullOrEmpty(dto.CustomerCommercialName)
                    && dto.CustomerConstitutionDate.HasValue
                    && !string.IsNullOrEmpty(dto.CustomerRegistrationNumber)
                    && !string.IsNullOrEmpty(dto.CustomerFolio)
                    && !string.IsNullOrEmpty(dto.CustomerBook)
                    && !string.IsNullOrEmpty(dto.CustomerCommercialPatentNumber)
                    && !string.IsNullOrEmpty(dto.CustomerCompanyPatentNumber);
            }

            return false;
        }


    }
}
