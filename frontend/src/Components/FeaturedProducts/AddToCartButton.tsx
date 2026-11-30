"use client";

import { useCart, type CartProduct } from "@/Context/CartContext";

type AddToCartButtonProps = {
  product: CartProduct;
};

export default function AddToCartButton({ product }: AddToCartButtonProps) {
  const { dispatch } = useCart();

  const handleAddToCart = (): void => {
    dispatch({
      type: "ADD_ITEM",
      payload: product,
    });
  };

  return (
    <button
      type="button"
      onClick={handleAddToCart}
      className="rounded-full bg-[#261916] px-4 py-2 text-xs text-[#F5EFE5] transition hover:bg-[#75483C] sm:text-sm"
    >
      افزودن به سبد خرید
    </button>
  );
}
