"use client";

import { useState } from "react";
import Image from "next/image";
import Link from "next/link";
import { useCart } from "@/Context/CartContext";
import {
  FaSearch,
  FaUser,
  FaShoppingBag,
  FaBars,
  FaTimes,
} from "react-icons/fa";

const navLinks = [
  { title: "صفحه اصلی", href: "/" },
  { title: "محصولات", href: "/products" },
  { title: "درباره ما", href: "/about" },
  { title: "تماس با ما", href: "/contact" },
];

export default function Header() {
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const { totalItems } = useCart();

  return (
    <header
      dir="rtl"
      className="sticky top-0 z-50 w-full border-b border-[#B69A68]/30 bg-[#F5EFE5]"
    >
      <div className="mx-auto flex max-w-7xl items-center justify-between px-4 py-3 md:px-6 md:py-4">
        <Link
          href="/"
          className="relative block h-16 w-32 shrink-0 md:h-20 md:w-40"
        >
          <Image
            src="/SweetShop Bakery Emblem.png"
            alt="SweetShop"
            fill
            priority
            sizes="(max-width: 768px) 128px, 160px"
            className="object-contain"
          />
        </Link>

        <nav className="hidden md:block">
          <ul className="flex items-center gap-6 lg:gap-8">
            {navLinks.map((link) => (
              <li key={link.href}>
                <Link
                  href={link.href}
                  className="text-sm font-medium text-[#261916] transition hover:text-[#B69A68] lg:text-base"
                >
                  {link.title}
                </Link>
              </li>
            ))}
          </ul>
        </nav>

        <div className="hidden items-center gap-4 md:flex">
          <button
            aria-label="جستجو"
            className="text-[#261916] transition hover:text-[#B69A68]"
          >
            <FaSearch size={17} />
          </button>

          <Link
            href="/login"
            aria-label="ورود"
            className="text-[#261916] transition hover:text-[#B69A68]"
          >
            <FaUser size={17} />
          </Link>

          <Link
            href="/cart"
            className="flex items-center gap-2 rounded-full bg-[#261916] px-5 py-2.5 text-sm text-[#F5EFE5] transition hover:bg-[#75483C]"
          >
            <span className="relative">
              <FaShoppingBag size={15} />
              {totalItems > 0 && (
                <span className="absolute -right-2 -top-2 flex h-4 min-w-4 items-center justify-center rounded-full bg-[#B69A68] px-1 text-[10px] font-bold text-white">
                  {totalItems}
                </span>
              )}
            </span>
            <span>سبد خرید</span>
          </Link>
        </div>

        <button
          onClick={() => setIsMenuOpen(!isMenuOpen)}
          className="flex h-10 w-10 items-center justify-center text-[#261916] md:hidden"
          aria-label={isMenuOpen ? "بستن منو" : "باز کردن منو"}
          aria-expanded={isMenuOpen}
        >
          {isMenuOpen ? <FaTimes size={22} /> : <FaBars size={22} />}
        </button>
      </div>

      {isMenuOpen && (
        <nav className="border-t border-[#B69A68]/30 bg-[#F5EFE5] px-5 py-5 md:hidden">
          <ul className="flex flex-col gap-5">
            {navLinks.map((link) => (
              <li key={link.href}>
                <Link
                  href={link.href}
                  onClick={() => setIsMenuOpen(false)}
                  className="block text-sm font-medium text-[#261916] transition hover:text-[#B69A68]"
                >
                  {link.title}
                </Link>
              </li>
            ))}

            <li className="border-t border-[#B69A68]/30 pt-5">
              <Link
                href="/login"
                onClick={() => setIsMenuOpen(false)}
                className="flex items-center gap-3 text-sm text-[#261916]"
              >
                <FaUser />
                ورود
              </Link>
            </li>

            <li>
              <Link
                href="/cart"
                onClick={() => setIsMenuOpen(false)}
                className="flex items-center justify-center gap-2 rounded-full bg-[#261916] px-5 py-3 text-sm text-[#F5EFE5] transition hover:bg-[#75483C]"
              >
                <FaShoppingBag />
                سبد خرید
                {totalItems > 0 && (
                  <span className="flex h-5 min-w-5 items-center justify-center rounded-full bg-[#B69A68] px-1 text-xs font-bold text-white">
                    {totalItems}
                  </span>
                )}
              </Link>
            </li>
          </ul>
        </nav>
      )}
    </header>
  );
}
