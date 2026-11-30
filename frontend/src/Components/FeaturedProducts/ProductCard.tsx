import AddToCartButton from "./AddToCartButton";

export type Product = {
  id: number;
  name: string;
  description: string;
  price: string;
  image: string;
  badge: string;
};
type ProductCardProps = {
  product:Product
};

export default function ProductCard({ product }: ProductCardProps) {
  return (
    <article
      dir="rtl"
      className="group h-full overflow-hidden rounded-2xl border border-[#B69A68]/20 bg-white/60 p-3 transition duration-300 hover:-translate-y-1 hover:shadow-xl sm:p-4"
    >
      <div className="relative h-64 overflow-hidden rounded-xl sm:h-60 md:h-72">
        <img
          src={product.image}
          alt={product.name}
          loading="lazy"
          className="h-full w-full object-cover transition duration-500 group-hover:scale-105"
        />

        {product.badge && (
          <span className="absolute right-4 top-4 rounded-full bg-[#261916] px-4 py-2 text-xs text-[#F5EFE5]">
            {product.badge}
          </span>
        )}
      </div>

      <div className="px-1 pt-5">
        <h3 className="text-lg font-bold text-[#261916]">{product.name}</h3>

        <p className="mt-2 min-h-12 text-sm leading-7 text-[#75483C]">
          {product.description}
        </p>

        <div className="mt-5 flex items-center justify-between border-t border-[#B69A68]/20 pt-4">
          <span className="text-lg font-bold text-[#261916]">
            {product.price}
            <span className="mr-1 text-xs font-normal">تومان</span>
          </span>

          <AddToCartButton
            product={{
              id: product.id,
              name: product.name,
              price: Number(product.price.replaceAll(",", "")),
              image: product.image,
            }}
          />
        </div>
      </div>
    </article>
  );
}
