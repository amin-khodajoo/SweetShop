import Link from "next/link";
import {
  FaInstagram,
  FaTelegram,
  FaPhone,
  FaLocationDot,
  FaEnvelope,
  FaWhatsapp,
} from "react-icons/fa6";

const quickLinks = [
  { title: "صفحه اصلی", href: "/" },
  { title: "محصولات", href: "/products" },
  { title: "درباره ما", href: "/about" },
  { title: "تماس با ما", href: "/contact" },
];

const categories = [
  { title: "کیک و شیرینی", href: "/products?category=cakes" },
  { title: "دسر و شکلات", href: "/products?category=desserts" },
  { title: "کوکی و بیسکویت", href: "/products?category=cookies" },
  { title: "نان و محصولات خاص", href: "/products?category=bread" },
];

export default function Footer() {
  return (
    <footer dir="rtl" className="bg-[#261916] text-[#F5EFE5]">
      <div className="mx-auto max-w-7xl px-5 py-14 sm:px-8 lg:px-10">
        <div className="grid grid-cols-1 gap-10 sm:grid-cols-2 lg:grid-cols-4 lg:gap-12">
          <div>
            <Link
              href="/"
              className="inline-block text-3xl font-bold tracking-wide text-[#B69A68]"
            >
              SweetShop
            </Link>

            <p className="mt-5 max-w-xs text-sm leading-8 text-[#F5EFE5]/65">
              تجربه‌ای شیرین از طعم‌های خاص و تازه؛ جایی که کیفیت، هنر و ظرافت
              در کنار هم قرار می‌گیرند.
            </p>

            <div className="mt-6 flex items-center gap-3">
              <a
                href="#"
                aria-label="Instagram"
                className="flex h-10 w-10 items-center justify-center rounded-full border border-[#B69A68]/30 text-[#B69A68] transition hover:border-[#B69A68] hover:bg-[#B69A68] hover:text-[#261916]"
              >
                <FaInstagram size={17} />
              </a>

              <a
                href="#"
                aria-label="Telegram"
                className="flex h-10 w-10 items-center justify-center rounded-full border border-[#B69A68]/30 text-[#B69A68] transition hover:border-[#B69A68] hover:bg-[#B69A68] hover:text-[#261916]"
              >
                <FaTelegram size={17} />
              </a>

              <a
                href="#"
                aria-label="Whatsapp"
                className="flex h-10 w-10 items-center justify-center rounded-full border border-[#B69A68]/30 text-[#B69A68] transition hover:border-[#B69A68] hover:bg-[#B69A68] hover:text-[#261916]"
              >
                <FaWhatsapp size={17} />
              </a>

              <a
                href="#"
                aria-label="Phone"
                className="flex h-10 w-10 items-center justify-center rounded-full border border-[#B69A68]/30 text-[#B69A68] transition hover:border-[#B69A68] hover:bg-[#B69A68] hover:text-[#261916]"
              >
                <FaPhone size={17} />
              </a>
            </div>
          </div>

          <div>
            <h3 className="mb-6 text-lg font-semibold text-[#B69A68]">
              دسترسی سریع
            </h3>

            <ul className="space-y-4">
              {quickLinks.map((link) => (
                <li key={link.href}>
                  <Link
                    href={link.href}
                    className="text-sm text-[#F5EFE5]/65 transition hover:text-[#B69A68]"
                  >
                    {link.title}
                  </Link>
                </li>
              ))}
            </ul>
          </div>

          <div>
            <h3 className="mb-6 text-lg font-semibold text-[#B69A68]">
              دسته‌بندی محصولات
            </h3>

            <ul className="space-y-4">
              {categories.map((category) => (
                <li key={category.href}>
                  <Link
                    href={category.href}
                    className="text-sm text-[#F5EFE5]/65 transition hover:text-[#B69A68]"
                  >
                    {category.title}
                  </Link>
                </li>
              ))}
            </ul>
          </div>

          <div>
            <h3 className="mb-6 text-lg font-semibold text-[#B69A68]">
              ارتباط با ما
            </h3>

            <ul className="space-y-5">
              <li className="flex items-center gap-3 text-sm text-[#F5EFE5]/65">
                <FaPhone className="shrink-0 text-[#B69A68]" size={15} />
                <span>شماره تماس فروشگاه</span>
              </li>

              <li className="flex items-center gap-3 text-sm text-[#F5EFE5]/65">
                <FaEnvelope className="shrink-0 text-[#B69A68]" size={15} />
                <span>ایمیل فروشگاه</span>
              </li>

              <li className="flex items-start gap-3 text-sm leading-7 text-[#F5EFE5]/65">
                <FaLocationDot
                  className="mt-1 shrink-0 text-[#B69A68]"
                  size={15}
                />
                <span>آدرس فروشگاه</span>
              </li>
            </ul>
          </div>
        </div>

        <div className="mt-14 border-t border-[#F5EFE5]/10 pt-6 text-center">
          <p className="text-xs text-[#F5EFE5]/45">
            © {new Date().getFullYear()} SweetShop. تمامی حقوق محفوظ است.
          </p>
        </div>
      </div>
    </footer>
  );
}
