"use client";

import { useRef } from "react";
import { ChevronLeft, ChevronRight } from "lucide-react";

import { Swiper, SwiperSlide } from "swiper/react";
import { Autoplay } from "swiper/modules";
import type { Swiper as SwiperType } from "swiper";

import "swiper/css";

type ProductsSliderProps = {
  children: React.ReactNode[];
};

export default function ProductsSlider({ children }: ProductsSliderProps) {
  const swiperRef = useRef<SwiperType | null>(null);

  return (
    <div className="relative">
      <button
        type="button"
        onClick={() => swiperRef.current?.slidePrev()}
        aria-label="محصول قبلی"
        className="absolute right-0 top-1/2 z-20 hidden h-11 w-11 -translate-y-1/2 items-center justify-center rounded-full border border-[#B69A68] bg-[#F5EFE5]/90 text-[#261916] shadow-md transition hover:bg-[#261916] hover:text-[#F5EFE5] md:flex"
      >
        <ChevronRight size={20} />
      </button>

      <button
        type="button"
        onClick={() => swiperRef.current?.slideNext()}
        aria-label="محصول بعدی"
        className="absolute left-0 top-1/2 z-20 hidden h-11 w-11 -translate-y-1/2 items-center justify-center rounded-full border border-[#B69A68] bg-[#F5EFE5]/90 text-[#261916] shadow-md transition hover:bg-[#261916] hover:text-[#F5EFE5] md:flex"
      >
        <ChevronLeft size={20} />
      </button>

      <Swiper
        dir="rtl"
        modules={[Autoplay]}
        onSwiper={(swiper) => {
          swiperRef.current = swiper;
        }}
        loop={true}
        speed={700}
        spaceBetween={20}
        slidesPerView={1.15}
        autoplay={{
          delay: 4000,
          disableOnInteraction: false,
          pauseOnMouseEnter: true,
        }}
        breakpoints={{
          640: {
            slidesPerView: 1.6,
          },
          1024: {
            slidesPerView: 3,
          },
        }}
        className="!px-0 !pb-6 md:!px-14"
      >
        {children.map((child, index) => (
          <SwiperSlide key={index} className="!h-auto">
            {child}
          </SwiperSlide>
        ))}
      </Swiper>
    </div>
  );
}
