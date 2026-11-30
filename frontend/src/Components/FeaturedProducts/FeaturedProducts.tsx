import ProductCard, { type Product } from "./ProductCard";
import ProductsSlider from "./ProductsSlider";

const products: Product[] = [
  {
    id: 1,
    name: "کیک شکلاتی ویژه",
    description: "ترکیبی از شکلات تلخ و خامه دست‌ساز",
    price: "۴۸۰,۰۰۰",
    image: "/images/products/chocolate-cake.jpg",
    badge: "پرفروش",
  },
  {
    id: 2,
    name: "چیزکیک توت‌فرنگی",
    description: "چیزکیک لطیف با سس توت‌فرنگی",
    price: "۳۹۰,۰۰۰",
    image: "/images/products/strawberry-cheesecake.jpg",
    badge: "جدید",
  },
  {
    id: 3,
    name: "ماکارون فرانسوی",
    description: "ماکارون دست‌ساز با طعم‌های متنوع",
    price: "۲۶۰,۰۰۰",
    image: "/images/products/macarons.jpg",
    badge: "",
  },
  {
    id: 4,
    name: "تارت میوه‌ای",
    description: "تارت تازه با میوه‌های فصل",
    price: "۳۲۰,۰۰۰",
    image: "/images/products/fruit-tart.jpg",
    badge: "",
  },
  {
    id: 5,
    name: "براونی شکلاتی",
    description: "براونی نرم با شکلات مرغوب",
    price: "۲۸۰,۰۰۰",
    image: "/images/products/brownie.jpg",
    badge: "",
  },
];

export default function FeaturedProducts() {
  return (
    <section className="w-full bg-[#F5EFE5] px-5 py-16 md:px-8 md:py-20">
      <div className="mx-auto max-w-7xl">
        <div className="mb-10 sm:mb-12">
          <span className="text-xs font-medium tracking-widest text-[#B69A68] md:text-sm">
            OUR SPECIAL SELECTION
          </span>

          <h2 className="mt-3 text-2xl font-bold text-[#261916] md:text-3xl">
            محصولات پیشنهادی
          </h2>

          <p className="mt-3 text-sm leading-8 text-[#75483C] md:text-base">
            انتخابی از خوش‌طعم‌ترین شیرینی‌ها و دسرهای دست‌ساز ما
          </p>
        </div>

        <ProductsSlider>
          {products.map((product) => (
            <ProductCard key={product.id} product={product} />
          ))}
        </ProductsSlider>
      </div>
    </section>
  );
}
