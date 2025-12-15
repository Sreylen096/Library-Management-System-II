using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace ProjectLibrary.Services
{
    public class MemberService
    {
        private readonly MemberRepository _memberRepository;

        public MemberService()
        {
            _memberRepository = new MemberRepository();
        }

        public List<Member> GetAllMembers()
        {
            return _memberRepository.GetAllMembers();
        }

        public Member GetMemberByID(int memberId)
        {
            return _memberRepository.GetMemberByID(memberId);
        }

        public bool AddMember(Member member, byte[] photo = null)
        {
            // Add any business logic here if needed, such as validation
            if (string.IsNullOrWhiteSpace(member.FirstName) || string.IsNullOrWhiteSpace(member.LastName))
            {
                throw new ArgumentException("Member's first and last names are required.");
            }

            return _memberRepository.AddMember(member, photo);
        }

        public bool UpdateMember(Member member, byte[] photo = null)
        {
            // Add any business logic here if needed
            if (member.ID <= 0)
            {
                throw new ArgumentException("Invalid Member ID.");
            }

            return _memberRepository.UpdateMember(member, photo);
        }

        public bool DeleteMember(int memberId)
        {
            // Add any business logic here if needed
            if (memberId <= 0)
            {
                throw new ArgumentException("Invalid Member ID.");
            }

            return _memberRepository.DeleteMember(memberId);
        }
        public (int TotalCount, int FemaleCount, int MaleCount) GetMemberCounts()
        {
            return _memberRepository.GetMemberCounts();
        }
        public DataTable SearchByMemberName(string name)
        {
            string query = "SELECT * FROM vGetAllMembers WHERE MemberName LIKE @MemberName";
            return Helper.Search(query, "@MemberName", "%" + name + "%");
        }
    }
}
